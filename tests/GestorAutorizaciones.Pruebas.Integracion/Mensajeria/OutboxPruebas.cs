using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GestorAutorizaciones.Aplicacion.Eventos.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Aplicacion.Interfaces.UnidadDeTrabajo;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.UnidadDeTrabajo;
using GestorAutorizaciones.Pruebas.Integracion.API;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Mensajeria;

[Collection("Sql")]
public sealed class OutboxPruebas(ContenedorSqlFixture fixture)
{
    private const string RUTA = "/api/v1/autorizaciones";
    private const string MENSAJE_FALLA = "Falla simulada despues de guardar.";
    private static readonly TimeSpan _esperaEntrega = TimeSpan.FromSeconds(3);

    [Fact]
    public async Task Crear_publica_AutorizacionCreada()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        var referencias = await AutorizacionesApiPruebas.LeerReferenciasAsync(fabrica.CadenaConexion);
        using var cliente = await fabrica.CrearClienteComoAsync("admin");

        var id = await CrearAsync(cliente, referencias, Guid.NewGuid(), 410.50m);

        (await fabrica.Harness.SeEntregoAsync<AutorizacionCreada>(e =>
            e.IdAutorizacion == id
            && e.Usuario == "admin"
            && e.MontoReclamadoTotal == 410.50m)).ShouldBeTrue();
    }

    [Fact]
    public async Task Si_falla_el_guardado_no_se_publica()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        fabrica.ConfigurarServicios = servicios =>
        {
            servicios.RemoveAll<IUnidadDeTrabajo>();
            servicios.AddScoped<IUnidadDeTrabajo>(proveedor =>
                new UnidadDeTrabajoQueFallaTrasGuardar(proveedor.GetRequiredService<ContextoAplicacion>()));
        };
        var referencias = await AutorizacionesApiPruebas.LeerReferenciasAsync(fabrica.CadenaConexion);
        using var cliente = await fabrica.CrearClienteComoAsync("admin");
        var clave = Guid.NewGuid();

        using var respuesta = await PublicarAsync(cliente, referencias, clave, 913.57m);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest, await respuesta.Content.ReadAsStringAsync());
        (await ContarAutorizacionesPorClaveAsync(fabrica.CadenaConexion, clave)).ShouldBe(0);
        (await ContarMensajesOutboxConAsync(fabrica.CadenaConexion, "913.57")).ShouldBe(0);
        await Task.Delay(_esperaEntrega);
        fabrica.Harness.ContarEntregados<AutorizacionCreada>(e => e.MontoReclamadoTotal == 913.57m).ShouldBe(0);
    }

    [Fact]
    public async Task El_mensaje_queda_en_el_outbox_dentro_de_la_misma_transaccion()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        var marca = Guid.NewGuid();
        await using var alcance = fabrica.Services.CreateAsyncScope();
        var contexto = alcance.ServiceProvider.GetRequiredService<ContextoAplicacion>();
        var publicador = alcance.ServiceProvider.GetRequiredService<IPublicadorEventos>();
        var estrategia = contexto.Database.CreateExecutionStrategy();

        await estrategia.ExecuteAsync(async () =>
        {
            await using var transaccion = await contexto.Database.BeginTransactionAsync();
            await publicador.PublicarAsync(EventoDePrueba(marca), CancellationToken.None);
            await contexto.SaveChangesAsync(true, CancellationToken.None);

            var enTransaccion = await contexto.Database
                .SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM [Mensajeria].[OutboxMessage] WHERE [Body] LIKE {0}", $"%{marca}%")
                .SingleAsync();
            enTransaccion.ShouldBe(1);
            await transaccion.RollbackAsync();
        });

        (await ContarMensajesOutboxConAsync(fabrica.CadenaConexion, marca.ToString())).ShouldBe(0);
        await Task.Delay(_esperaEntrega);
        fabrica.Harness.ContarEntregados<AutorizacionCreada>(e => e.IdAutorizacion == marca).ShouldBe(0);
    }

    [Fact]
    public async Task Crear_concurrente_con_misma_clave_publica_un_solo_AutorizacionCreada()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        var referencias = await AutorizacionesApiPruebas.LeerReferenciasAsync(fabrica.CadenaConexion);
        using var cliente = await fabrica.CrearClienteComoAsync("admin");
        var clave = Guid.NewGuid();

        var resultados = await Task.WhenAll(Enumerable.Range(0, 10).Select(async _ =>
        {
            using var respuesta = await PublicarAsync(cliente, referencias, clave, 655.55m);
            return respuesta.StatusCode;
        }));

        resultados.Count(r => r == HttpStatusCode.Created).ShouldBe(1);
        resultados.Count(r => r == HttpStatusCode.OK).ShouldBe(9);
        var id = await ObtenerIdPorClaveAsync(fabrica.CadenaConexion, clave);
        (await fabrica.Harness.SeEntregoAsync<AutorizacionCreada>(e => e.IdAutorizacion == id)).ShouldBeTrue();
        await Task.Delay(_esperaEntrega);
        fabrica.Harness.ContarEntregados<AutorizacionCreada>(e => e.IdAutorizacion == id).ShouldBe(1);
        (await ContarMensajesOutboxConAsync(fabrica.CadenaConexion, id.ToString())).ShouldBe(0);
    }

    [Fact]
    public async Task Inactivar_publica_AutorizacionInactivada()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        var referencias = await AutorizacionesApiPruebas.LeerReferenciasAsync(fabrica.CadenaConexion);
        using var cliente = await fabrica.CrearClienteComoAsync("admin");
        using var creada = await PublicarAsync(cliente, referencias, Guid.NewGuid(), 120m);
        creada.StatusCode.ShouldBe(HttpStatusCode.Created, await creada.Content.ReadAsStringAsync());
        var datos = (await creada.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("datos");
        var id = datos.GetProperty("id").GetGuid();
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, $"{RUTA}/{id}/inactivacion")
        {
            Content = JsonContent.Create(new { motivo = "Duplicada por el prestador" })
        };
        solicitud.Headers.TryAddWithoutValidation("If-Match", $"\"{datos.GetProperty("version").GetString()}\"");

        using var inactivada = await cliente.SendAsync(solicitud);

        inactivada.StatusCode.ShouldBe(HttpStatusCode.OK, await inactivada.Content.ReadAsStringAsync());
        (await fabrica.Harness.SeEntregoAsync<AutorizacionInactivada>(e =>
            e.IdAutorizacion == id
            && !e.Activo
            && e.Motivo == "Duplicada por el prestador")).ShouldBeTrue();
    }

    private static AutorizacionCreada EventoDePrueba(Guid id) =>
        new(id, "PRUEBA", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1m, 1m, 0m, true, DateTime.UtcNow, "prueba");

    private static async Task<Guid> CrearAsync(HttpClient cliente, AutorizacionesApiPruebas.Referencias referencias, Guid clave, decimal monto)
    {
        using var respuesta = await PublicarAsync(cliente, referencias, clave, monto);
        respuesta.StatusCode.ShouldBe(HttpStatusCode.Created, await respuesta.Content.ReadAsStringAsync());
        return (await respuesta.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("datos").GetProperty("id").GetGuid();
    }

    private static async Task<HttpResponseMessage> PublicarAsync(
        HttpClient cliente, AutorizacionesApiPruebas.Referencias referencias, Guid clave, decimal monto)
    {
        var cuerpo = new
        {
            idAfiliado = referencias.IdAfiliado,
            idPrestador = referencias.IdPrestador,
            idIntermediario = referencias.IdIntermediario,
            detalles = new[] { new { idServicio = referencias.IdServicio, montoReclamado = monto } }
        };
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, RUTA) { Content = JsonContent.Create(cuerpo) };
        solicitud.Headers.Add("Idempotency-Key", clave.ToString());
        return await cliente.SendAsync(solicitud);
    }

    private static async Task<int> ContarAutorizacionesPorClaveAsync(string cadena, Guid clave)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand("SELECT COUNT(*) FROM ARS.Autorizaciones WHERE ClaveIdempotencia = @clave", conexion);
        comando.Parameters.AddWithValue("@clave", clave);
        return (int)(await comando.ExecuteScalarAsync())!;
    }

    private static async Task<Guid> ObtenerIdPorClaveAsync(string cadena, Guid clave)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand("SELECT Id FROM ARS.Autorizaciones WHERE ClaveIdempotencia = @clave", conexion);
        comando.Parameters.AddWithValue("@clave", clave);
        return (Guid)(await comando.ExecuteScalarAsync())!;
    }

    private static async Task<int> ContarMensajesOutboxConAsync(string cadena, string texto)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand("SELECT COUNT(*) FROM Mensajeria.OutboxMessage WHERE Body LIKE @texto", conexion);
        comando.Parameters.AddWithValue("@texto", $"%{texto}%");
        return (int)(await comando.ExecuteScalarAsync())!;
    }

    private sealed class UnidadDeTrabajoQueFallaTrasGuardar(ContextoAplicacion contexto) : IUnidadDeTrabajo
    {
        private readonly UnidadDeTrabajo _interna = new(contexto);

        public async Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default, bool guardarLogsAuditorias = true)
        {
            var creaAutorizacion = contexto.ChangeTracker.Entries<Autorizacion>().Any(e => e.State == EntityState.Added);
            var filas = await _interna.GuardarCambiosAsync(cancelacion, guardarLogsAuditorias);
            if (creaAutorizacion)
            {
                throw new ExcepcionValidacion(MENSAJE_FALLA);
            }

            return filas;
        }

        public void IniciarTransaccion() => _interna.IniciarTransaccion();

        public void Confirmar() => _interna.Confirmar();

        public void DeshacerTransaccion() => _interna.DeshacerTransaccion();

        public int GuardarCambios() => _interna.GuardarCambios();

        public Task IniciarTransaccionAsync() => _interna.IniciarTransaccionAsync();

        public bool ExisteTransaccionActiva() => _interna.ExisteTransaccionActiva();

        public Task ConfirmarTransaccionAsync() => _interna.ConfirmarTransaccionAsync();

        public Task DeshacerTransaccionAsync() => _interna.DeshacerTransaccionAsync();

        public Task EjecutarSqlDirectoAsync(string sql) => _interna.EjecutarSqlDirectoAsync(sql);

        public Task<T> EjecutarEnTransaccionAsync<T>(Func<Task<T>> operacion, CancellationToken cancelacion) =>
            _interna.EjecutarEnTransaccionAsync(operacion, cancelacion);

        public void DescartarCambios() => _interna.DescartarCambios();
    }
}
