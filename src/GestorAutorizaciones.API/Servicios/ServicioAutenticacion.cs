using System.Security.Claims;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;
using GestorAutorizaciones.Dominio.Constantes.Permisos.Maestro;
using GestorAutorizaciones.Infraestructura.Interceptores;

namespace GestorAutorizaciones.API.Servicios;

public class ServicioAutenticacion(IHttpContextAccessor accesor) : IServicioAutenticacion
{
    private const string USUARIO_SISTEMA = "Sistema";
    private const string ID_SISTEMA = "0";

    private static readonly IReadOnlySet<string> _vacio = new HashSet<string>();

    public bool EsSistema { get; set; }

    public bool EsUsuarioMaestro => Permisos().Contains(PermisosMaestro.VER);

    public string UsuarioSistema => USUARIO_SISTEMA;

    public string NombreUsuario => LeerClaim(ClaimTypes.Name) ?? USUARIO_SISTEMA;

    public string IdUsuario => LeerClaim(ClaimTypes.NameIdentifier) ?? ID_SISTEMA;

    public bool TienePermiso(string permiso)
    {
        var propios = Permisos();
        return propios.Contains(PermisosMaestro.VER) || propios.Contains(permiso);
    }

    public bool TienePermiso(string[] permisos)
    {
        var propios = Permisos();
        return propios.Contains(PermisosMaestro.VER) || permisos.Any(propios.Contains);
    }

    private ClaimsPrincipal? UsuarioAutenticado()
    {
        if (EsSistema)
        {
            return null;
        }

        var usuario = accesor.HttpContext?.User;
        return usuario?.Identity?.IsAuthenticated == true ? usuario : null;
    }

    private string? LeerClaim(string tipo)
    {
        var valor = UsuarioAutenticado()?.FindFirst(tipo)?.Value;
        return string.IsNullOrWhiteSpace(valor) ? null : valor;
    }

    private IReadOnlySet<string> Permisos()
    {
        var usuario = UsuarioAutenticado();
        var contexto = accesor.HttpContext;
        if (usuario is null || contexto is null)
        {
            return _vacio;
        }

        if (contexto.Items[ManejadorPermisos.CLAVE_ITEMS_PERMISOS] is IReadOnlySet<string> enItems)
        {
            return enItems;
        }

        var servicioPermisos = contexto.RequestServices?.GetService<IServicioPermisos>();
        if (servicioPermisos is null)
        {
            return _vacio;
        }

        var roles = usuario.FindAll(ClaimTypes.Role).Select(claim => claim.Value);
        var permisos = servicioPermisos.ObtenerPermisosDeRolesAsync(roles, contexto.RequestAborted).GetAwaiter().GetResult();
        contexto.Items[ManejadorPermisos.CLAVE_ITEMS_PERMISOS] = permisos;
        return permisos;
    }
}
