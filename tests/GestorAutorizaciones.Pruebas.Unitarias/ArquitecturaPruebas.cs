using System.Reflection;
using GestorAutorizaciones.Dominio.Entidades.Comun;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias;

public class ArquitecturaPruebas
{
    private const string PREFIJO = "GestorAutorizaciones.";

    private static string[] ReferenciasInternas(Assembly ensamblado) =>
        ensamblado.GetReferencedAssemblies()
            .Select(referencia => referencia.Name ?? string.Empty)
            .Where(nombre => nombre.StartsWith(PREFIJO, StringComparison.Ordinal))
            .ToArray();

    [Fact]
    public void Dominio_no_depende_de_otras_capas()
    {
        var referencias = ReferenciasInternas(typeof(EntidadBase<>).Assembly);

        referencias.ShouldBeEmpty();
    }

    [Fact]
    public void Aplicacion_no_depende_de_Infraestructura_ni_API()
    {
        var ensamblado = Assembly.Load("GestorAutorizaciones.Aplicacion");

        var referencias = ReferenciasInternas(ensamblado);

        referencias.ShouldNotContain("GestorAutorizaciones.Infraestructura");
        referencias.ShouldNotContain("GestorAutorizaciones.API");
    }
}
