using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Constantes;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.API;

[Collection("Sql")]
public sealed class TraficoHttpPruebas(ContenedorSqlFixture fixture)
{
    private const string RUTA_LOGIN = "/api/v1/autenticacion/iniciar-sesion";

    [Fact]
    public async Task Login_guarda_cuerpo_cifrado_sin_contrasenia_en_claro()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.PostAsJsonAsync(RUTA_LOGIN, new { nombreUsuario = "admin", contrasenia = "Demo#2026" });

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var registro = fabrica.ColaAuditoria.Trafico.Single(t => t.Ruta == RUTA_LOGIN);
        registro.RequestBody.ShouldNotBeNullOrEmpty();
        registro.RequestBody.ShouldNotContain("Demo#2026");
        registro.RequestBody.ShouldNotContain("contrasenia");
        var servicio = (GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido.IServicioCifrado)
            fabrica.Services.GetService(typeof(GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido.IServicioCifrado))!;
        servicio.Descifrar(registro.RequestBody).ShouldContain("Demo#2026");
        registro.IdUsuario.ShouldBeNull();
        var token = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync()).RootElement.GetProperty("datos").GetProperty("token").GetString()!;
        registro.ResponseBody.ShouldNotBeNullOrEmpty();
        registro.ResponseBody.ShouldNotContain(token);
        servicio.Descifrar(registro.ResponseBody).ShouldContain(token);
    }

    [Fact]
    public async Task Listado_grande_se_trunca()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = await fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync("/api/v1/autorizaciones?tamanioPagina=200");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var completo = await respuesta.Content.ReadAsStringAsync();
        completo.Length.ShouldBeGreaterThan(32 * 1024);
        var registro = fabrica.ColaAuditoria.Trafico.Single(t => t.Ruta == "/api/v1/autorizaciones");
        registro.ResponseBody.ShouldNotBeNull();
        registro.ResponseBody.ShouldEndWith("\u2026[truncado]");
        registro.ResponseBody.Length.ShouldBeLessThanOrEqualTo(32 * 1024 + 20);
    }

    [Fact]
    public async Task Registra_codigo_duracion_metodo_ruta_y_querystring()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = await fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync("/api/v1/autorizaciones?tamanioPagina=1");

        var registro = fabrica.ColaAuditoria.Trafico.Single(t => t.Ruta == "/api/v1/autorizaciones");
        registro.CodigoHttp.ShouldBe((int)respuesta.StatusCode);
        registro.Metodo.ShouldBe("GET");
        registro.QueryString.ShouldBe("?tamanioPagina=1");
        registro.DuracionMs.ShouldBeGreaterThanOrEqualTo(0);
        registro.NombreUsuario.ShouldBe("admin");
        registro.IdUsuario.ShouldNotBeNullOrEmpty();
        registro.Timestamp.ShouldBeGreaterThan(DateTime.UtcNow.AddMinutes(-5));
    }

    [Fact]
    public async Task Error_registra_el_codigo_final_y_captura_el_cuerpo_de_error()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync("/api/v1/autorizaciones");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        var registro = fabrica.ColaAuditoria.Trafico.Single(t => t.Ruta == "/api/v1/autorizaciones");
        registro.CodigoHttp.ShouldBe(401);
        registro.ResponseBody.ShouldNotBeNull();
        registro.ResponseBody.ShouldContain(MensajesValidacion.NO_AUTENTICADO);
    }

    [Fact]
    public async Task No_registra_salud()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync("/salud/vivo");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);

        fabrica.ColaAuditoria.Trafico.ShouldBeEmpty();
    }

    [Fact]
    public async Task Cuerpo_de_solicitud_grande_se_trunca()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = fabrica.CrearClienteAnonimo();
        var cuerpo = "{\"relleno\":\"" + new string('a', 40 * 1024) + "\"}";
        using var contenido = new StringContent(cuerpo, Encoding.UTF8, "application/json");

        using var respuesta = await cliente.PostAsync("/api/v1/autorizaciones", contenido);

        var registro = fabrica.ColaAuditoria.Trafico.Single(t => t.Ruta == "/api/v1/autorizaciones");
        registro.RequestBody.ShouldNotBeNull();
        registro.RequestBody.ShouldEndWith("…[truncado]");
        registro.RequestBody.Length.ShouldBeLessThanOrEqualTo(32 * 1024 + 20);
    }

    [Fact]
    public async Task Sin_clave_el_login_guarda_la_marca_y_nunca_el_cuerpo_en_claro()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        await using var sinClave = fabrica.WithWebHostBuilder(b => b.UseSetting("Cifrado:Clave", string.Empty));
        using var cliente = sinClave.CreateClient();

        using var respuesta = await cliente.PostAsJsonAsync(RUTA_LOGIN, new { nombreUsuario = "admin", contrasenia = "Demo#2026" });

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var registro = fabrica.ColaAuditoria.Trafico.Single(t => t.Ruta == RUTA_LOGIN);
        registro.RequestBody.ShouldBe("[cifrado-no-disponible]");
        registro.ResponseBody.ShouldBe("[cifrado-no-disponible]");
    }

    [Fact]
    public async Task Si_cifrar_falla_se_registra_igual_con_la_marca()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        await using var conFallo = fabrica.WithWebHostBuilder(b => b.ConfigureTestServices(servicios =>
        {
            servicios.RemoveAll<IServicioCifrado>();
            servicios.AddSingleton<IServicioCifrado, ServicioCifradoQueFalla>();
        }));
        using var cliente = conFallo.CreateClient();

        using var respuesta = await cliente.PostAsJsonAsync(RUTA_LOGIN, new { nombreUsuario = "admin", contrasenia = "Demo#2026" });

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var registro = fabrica.ColaAuditoria.Trafico.Single(t => t.Ruta == RUTA_LOGIN);
        registro.CodigoHttp.ShouldBe(200);
        registro.Metodo.ShouldBe("POST");
        registro.RequestBody.ShouldBe("[cifrado-no-disponible]");
        registro.ResponseBody.ShouldBe("[cifrado-no-disponible]");
    }

    [Fact]
    public async Task El_valor_del_header_Authorization_nunca_se_almacena()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = await fabrica.CrearClienteComoAsync("admin");
        var token = cliente.DefaultRequestHeaders.Authorization!.Parameter!;

        using var respuesta = await cliente.GetAsync("/api/v1/autorizaciones?tamanioPagina=1");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var registros = fabrica.ColaAuditoria.Trafico.ToList();
        registros.ShouldNotBeEmpty();
        foreach (var registro in registros.Where(r => r.Ruta == "/api/v1/autorizaciones"))
        {
            JsonSerializer.Serialize(registro).ShouldNotContain(token);
        }
    }

    [Fact]
    public async Task La_cedula_del_afiliado_en_la_query_se_enmascara()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = await fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync("/api/v1/autorizaciones?numeroDocumentoAfiliado=00100000001&tamanioPagina=1");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var registro = fabrica.ColaAuditoria.Trafico.Single(t => t.Ruta == "/api/v1/autorizaciones");
        registro.QueryString.ShouldNotBeNull();
        registro.QueryString.ShouldNotContain("00100000001");
        registro.QueryString.ShouldContain("numeroDocumentoAfiliado=***");
        registro.QueryString.ShouldContain("tamanioPagina=1");
    }

    private sealed class ServicioCifradoQueFalla : IServicioCifrado
    {
        public bool Disponible => true;

        public string Cifrar(string texto) => throw new InvalidOperationException("fallo simulado");

        public string Descifrar(string cifrado) => throw new InvalidOperationException("fallo simulado");
    }
}
