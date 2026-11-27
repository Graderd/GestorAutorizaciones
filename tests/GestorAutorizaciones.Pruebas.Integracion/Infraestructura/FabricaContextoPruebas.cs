using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using Microsoft.EntityFrameworkCore;

namespace GestorAutorizaciones.Pruebas.Integracion.Infraestructura;

public sealed class FabricaContextoPruebas(string cadenaConexion) : IDbContextFactory<ContextoAplicacion>
{
    public ContextoAplicacion CreateDbContext()
    {
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>().UseSqlServer(cadenaConexion).Options;
        return new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System);
    }
}
