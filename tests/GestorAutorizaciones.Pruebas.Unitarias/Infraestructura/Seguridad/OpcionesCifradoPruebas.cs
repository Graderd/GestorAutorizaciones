using GestorAutorizaciones.Infraestructura.Extensiones;
using GestorAutorizaciones.Infraestructura.Seguridad;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura.Seguridad;

public class OpcionesCifradoPruebas
{
    private const string CLAVE_VALIDA = "UFJVRUJBUy1jbGF2ZS1hZXMtMzItYnl0ZXMtMDEyMzQ=";

    [Theory]
    [InlineData("Production")]
    [InlineData("Staging")]
    public void Sin_clave_fuera_de_desarrollo_falla_la_validacion(string entorno)
    {
        using var proveedor = Construir(entorno, string.Empty, true);

        var excepcion = Should.Throw<OptionsValidationException>(() => proveedor.GetRequiredService<IOptions<OpcionesCifrado>>().Value);

        excepcion.Message.ShouldContain("Cifrado:Clave");
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Pruebas")]
    public void Sin_clave_en_desarrollo_o_pruebas_es_valido(string entorno)
    {
        using var proveedor = Construir(entorno, string.Empty, true);

        proveedor.GetRequiredService<IOptions<OpcionesCifrado>>().Value.Clave.ShouldBeEmpty();
    }

    [Fact]
    public void Sin_clave_con_trafico_deshabilitado_es_valido_en_produccion()
    {
        using var proveedor = Construir("Production", string.Empty, false);

        proveedor.GetRequiredService<IOptions<OpcionesCifrado>>().Value.Clave.ShouldBeEmpty();
    }

    [Fact]
    public void Clave_invalida_falla_en_cualquier_entorno()
    {
        using var proveedor = Construir("Development", "no-es-base64", true);

        Should.Throw<OptionsValidationException>(() => proveedor.GetRequiredService<IOptions<OpcionesCifrado>>().Value);
    }

    [Fact]
    public void Clave_valida_en_produccion_es_valida()
    {
        using var proveedor = Construir("Production", CLAVE_VALIDA, true);

        proveedor.GetRequiredService<IOptions<OpcionesCifrado>>().Value.Clave.ShouldBe(CLAVE_VALIDA);
    }

    private static ServiceProvider Construir(string entorno, string clave, bool traficoHabilitado)
    {
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Cifrado:Clave"] = clave,
                ["TraficoHttp:Habilitado"] = traficoHabilitado ? "true" : "false"
            })
            .Build();
        var ambiente = Substitute.For<IHostEnvironment>();
        ambiente.EnvironmentName.Returns(entorno);
        var servicios = new ServiceCollection();
        servicios.AddSingleton(ambiente);
        servicios.AddLogging();
        servicios.AgregarAuditoriaMongo(configuracion);
        return servicios.BuildServiceProvider();
    }
}
