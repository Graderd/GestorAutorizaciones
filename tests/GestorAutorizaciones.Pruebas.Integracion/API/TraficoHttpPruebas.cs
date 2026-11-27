using System.Net;
using System.Net.Http.Json;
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
    public async Task Error_registra_el_codigo_final_y_el_cuerpo_de_error()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync("/api/v1/autorizaciones");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        var registro = fabrica.ColaAuditoria.Trafico.Single(t => t.Ruta == "/api/v1/autorizaciones");
        registro.CodigoHttp.ShouldBe(401);
    }

    [Fact]
    public async Task No_registra_salud()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync("/salud/live");

        fabrica.ColaAuditoria.Trafico.ShouldBeEmpty();
    }
}
