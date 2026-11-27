using System.Net;
using System.Text.Json;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.API;

[Collection("Sql")]
public sealed class SaludApiPruebas(ContenedorSqlFixture fixture)
{
    [Fact]
    public async Task Vivo_responde_200_sin_dependencias()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync("/salud/vivo");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var cuerpo = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync()).RootElement;
        cuerpo.GetProperty("estado").GetString().ShouldBe("Healthy");
        cuerpo.GetProperty("entradas").GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public async Task Listo_reporta_cada_dependencia()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync("/salud/listo");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var cuerpo = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync()).RootElement;
        cuerpo.GetProperty("estado").GetString().ShouldBe("Healthy");
        var entradas = cuerpo.GetProperty("entradas").EnumerateArray().ToDictionary(
            e => e.GetProperty("nombre").GetString()!,
            e => e);
        entradas.Keys.ShouldBe(["sqlserver", "mongodb", "rabbitmq", "redis"], ignoreOrder: true);
        entradas["sqlserver"].GetProperty("estado").GetString().ShouldBe("Healthy");
        entradas["sqlserver"].TryGetProperty("duracionMs", out _).ShouldBeTrue();
        foreach (var nombre in new[] { "mongodb", "rabbitmq", "redis" })
        {
            entradas[nombre].GetProperty("descripcion").GetString().ShouldBe("No configurado");
        }
    }

    [Fact]
    public async Task Listo_responde_503_si_una_dependencia_configurada_falla()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        fabrica.ConfigurarServicios = servicios => servicios.AddHealthChecks()
            .AddCheck("dependencia-caida", () => HealthCheckResult.Unhealthy("secreto-interno-xyz"), ["listo"]);
        using var cliente = fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync("/salud/listo");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        var cuerpo = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync()).RootElement;
        cuerpo.GetProperty("estado").GetString().ShouldBe("Unhealthy");
        cuerpo.GetRawText().ShouldNotContain("secreto-interno-xyz");
    }

    [Fact]
    public async Task Respuesta_incluye_TraceId_W3C()
    {
        await using var fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        using var cliente = fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync("/api/v1/autorizaciones");

        var traceId = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync()).RootElement.GetProperty("traceId").GetString();
        traceId.ShouldNotBeNull();
        traceId.Length.ShouldBe(32);
        traceId.ShouldAllBe(c => Uri.IsHexDigit(c));
    }
}
