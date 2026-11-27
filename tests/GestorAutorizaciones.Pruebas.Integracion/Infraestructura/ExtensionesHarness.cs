using MassTransit.Testing;

namespace GestorAutorizaciones.Pruebas.Integracion.Infraestructura;

public static class ExtensionesHarness
{
    public static Task<bool> SeEntregoAsync<T>(this ITestHarness harness, Func<T, bool> filtro) where T : class
    {
        return harness.Consumed.Any<T>(m => filtro(m.Context.Message));
    }

    public static int ContarEntregados<T>(this ITestHarness harness, Func<T, bool> filtro) where T : class
    {
        return harness.Consumed.Select<T>().Count(m => filtro(m.Context.Message))
            + harness.Published.Select<T>().Count(m => filtro(m.Context.Message));
    }
}
