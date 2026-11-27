namespace GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;

public interface IServicioPermisos
{
    Task<IReadOnlySet<string>> ObtenerPermisosDeRolesAsync(IEnumerable<string> roles, CancellationToken cancelacion);
}
