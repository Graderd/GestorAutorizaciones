using GestorAutorizaciones.Infraestructura.Extensiones;
using GestorAutorizaciones.Infraestructura.Mensajeria;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura.Mensajeria;

public class OpcionesRabbitMqPruebas
{
    [Theory]
    [InlineData("Production")]
    [InlineData("Staging")]
    public void Sin_Host_fuera_de_desarrollo_falla_la_validacion(string entorno)
    {
        using var proveedor = Construir(entorno, string.Empty);

        var excepcion = Should.Throw<OptionsValidationException>(() => proveedor.GetRequiredService<IOptions<OpcionesRabbitMq>>().Value);

        excepcion.Message.ShouldContain("RabbitMq:Host");
    }

    [Theory]
    [InlineData("Development")]
    [InlineData(OpcionesRabbitMq.ENTORNO_PRUEBAS)]
    public void Sin_Host_en_desarrollo_o_pruebas_es_valido(string entorno)
    {
        using var proveedor = Construir(entorno, string.Empty);

        proveedor.GetRequiredService<IOptions<OpcionesRabbitMq>>().Value.Host.ShouldBeEmpty();
    }

    [Fact]
    public void Con_Host_en_produccion_es_valido()
    {
        using var proveedor = Construir("Production", "rabbitmq");

        proveedor.GetRequiredService<IOptions<OpcionesRabbitMq>>().Value.Host.ShouldBe("rabbitmq");
    }

    private static ServiceProvider Construir(string entorno, string host)
    {
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["RabbitMq:Host"] = host })
            .Build();
        var ambiente = Substitute.For<IHostEnvironment>();
        ambiente.EnvironmentName.Returns(entorno);
        var servicios = new ServiceCollection();
        servicios.AddSingleton(ambiente);
        servicios.AgregarMensajeria(configuracion);
        return servicios.BuildServiceProvider();
    }
}
