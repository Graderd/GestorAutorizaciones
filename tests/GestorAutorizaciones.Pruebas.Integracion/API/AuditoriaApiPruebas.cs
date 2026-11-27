using System.Net;
using System.Net.Http.Json;
using GestorAutorizaciones.Dominio.Enumerables;
using GestorAutorizaciones.Pruebas.Integracion.Auditoria;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.API;

[Collection("Sql")]
public sealed class AuditoriaApiPruebas(ContenedorSqlFixture fixture)
{
    private const string RUTA = "/api/v1/autorizaciones";

    [Fact]
    public async Task Crear_y_consultar_encolan_registros_de_auditoria()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        var referencias = await AutorizacionesApiPruebas.LeerReferenciasAsync(fabrica.CadenaConexion);
        using var cliente = await fabrica.CrearClienteComoAsync("admin");

        using var creada = await PublicarAsync(cliente, referencias);
        creada.StatusCode.ShouldBe(HttpStatusCode.Created, await creada.Content.ReadAsStringAsync());
        using var obtenida = await cliente.GetAsync(creada.Headers.Location);
        obtenida.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var listada = await cliente.GetAsync(RUTA);
        listada.StatusCode.ShouldBe(HttpStatusCode.OK);

        var registros = fabrica.ColaAuditoria.Registros.ToList();
        registros.ShouldContain(r => r.Tipo == TipoAuditoria.Crear && r.NombreTabla == "Autorizaciones" && r.PrimaryKey != string.Empty && r.IdUsuario != "0");
        registros.ShouldContain(r => r.Tipo == TipoAuditoria.Consultar && r.PrimaryKey != string.Empty && r.ValoresConsultados != null);
        registros.ShouldContain(r => r.Tipo == TipoAuditoria.Consultar && r.PrimaryKey == string.Empty && r.ValoresConsultados!.Contains("cantidad"));
    }

    [Fact]
    public async Task Con_mongo_detenido_la_creacion_de_autorizacion_responde_201()
    {
        await using var contenedor = ContenedorMongo.Crear();
        await contenedor.StartAsync();
        var cadena = ContenedorMongo.CadenaConTiempoCorto(contenedor.GetConnectionString());
        await contenedor.StopAsync();

        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture, cadena);
        var referencias = await AutorizacionesApiPruebas.LeerReferenciasAsync(fabrica.CadenaConexion);
        using var cliente = await fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await PublicarAsync(cliente, referencias);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Created, await respuesta.Content.ReadAsStringAsync());
    }

    private static async Task<HttpResponseMessage> PublicarAsync(HttpClient cliente, AutorizacionesApiPruebas.Referencias referencias)
    {
        var cuerpo = new
        {
            idAfiliado = referencias.IdAfiliado,
            idPrestador = referencias.IdPrestador,
            idIntermediario = referencias.IdIntermediario,
            detalles = new[] { new { idServicio = referencias.IdServicio, montoReclamado = 300m } }
        };
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, RUTA) { Content = JsonContent.Create(cuerpo) };
        solicitud.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        return await cliente.SendAsync(solicitud);
    }
}
