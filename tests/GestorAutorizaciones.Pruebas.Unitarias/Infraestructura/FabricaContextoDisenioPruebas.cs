using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using Shouldly;
using Xunit;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura;

[Collection("VariablesEntorno")]
public class FabricaContextoDisenioPruebas
{
    private const string VARIABLE = "ConnectionStrings__BaseDatos";

    [Fact]
    public void Crear_SinVariableDeEntorno_LanzaExcepcionExplicita()
    {
        var anterior = Environment.GetEnvironmentVariable(VARIABLE);
        Environment.SetEnvironmentVariable(VARIABLE, null);
        try
        {
            var accion = () => new FabricaContextoDisenio().CreateDbContext([]);

            accion.ShouldThrow<InvalidOperationException>().Message.ShouldContain(VARIABLE);
        }
        finally
        {
            Environment.SetEnvironmentVariable(VARIABLE, anterior);
        }
    }

    [Fact]
    public void Crear_ConVariableDeEntorno_ConstruyeContexto()
    {
        var anterior = Environment.GetEnvironmentVariable(VARIABLE);
        Environment.SetEnvironmentVariable(VARIABLE, "Server=localhost;Database=Prueba;Integrated Security=True;TrustServerCertificate=True");
        try
        {
            using var contexto = new FabricaContextoDisenio().CreateDbContext([]);

            contexto.ShouldNotBeNull();
        }
        finally
        {
            Environment.SetEnvironmentVariable(VARIABLE, anterior);
        }
    }
}
