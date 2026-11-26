using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Contextos;

public class FabricaContextoDisenio : IDesignTimeDbContextFactory<ContextoAplicacion>
{
    private const string CADENA_POR_DEFECTO =
        "Server=localhost,1433;Database=GestorAutorizaciones;User Id=sa;Password=Contrasenia_Local_123;TrustServerCertificate=True";

    public ContextoAplicacion CreateDbContext(string[] args)
    {
        var cadena = Environment.GetEnvironmentVariable("ConnectionStrings__BaseDatos") ?? CADENA_POR_DEFECTO;
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>()
            .UseSqlServer(cadena)
            .Options;
        return new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System);
    }
}
