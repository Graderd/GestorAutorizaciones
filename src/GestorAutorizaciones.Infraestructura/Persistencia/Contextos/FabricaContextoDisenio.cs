using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Contextos;

public class FabricaContextoDisenio : IDesignTimeDbContextFactory<ContextoAplicacion>
{
    private const string VARIABLE_CADENA = "ConnectionStrings__BaseDatos";

    public ContextoAplicacion CreateDbContext(string[] args)
    {
        var cadena = Environment.GetEnvironmentVariable(VARIABLE_CADENA)
            ?? throw new InvalidOperationException($"Defina la variable de entorno {VARIABLE_CADENA} para las herramientas de diseno.");
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>()
            .UseSqlServer(cadena)
            .Options;
        return new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System);
    }
}
