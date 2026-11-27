using System.Security.Claims;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Constantes.Permisos.Maestro;

namespace GestorAutorizaciones.API.Servicios;

public class ServicioAutenticacion(IHttpContextAccessor accesor) : IServicioAutenticacion
{
    private const string USUARIO_SISTEMA = "Sistema";
    private const string ID_SISTEMA = "0";

    public bool EsSistema { get; set; }

    public bool EsUsuarioMaestro => TienePermiso(PermisosMaestro.VER);

    public string UsuarioSistema => USUARIO_SISTEMA;

    public string NombreUsuario => LeerClaim(ClaimTypes.Name) ?? USUARIO_SISTEMA;

    public string IdUsuario => LeerClaim(ClaimTypes.NameIdentifier) ?? ID_SISTEMA;

    public bool TienePermiso(string permiso)
    {
        return Permisos().Contains(permiso);
    }

    public bool TienePermiso(string[] permisos)
    {
        var propios = Permisos();
        return permisos.Any(propios.Contains);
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

    private HashSet<string> Permisos()
    {
        var usuario = UsuarioAutenticado();
        if (usuario is null)
        {
            return [];
        }

        return usuario.Claims
            .Where(claim => claim.Type == TiposClaims.PERMISO)
            .Select(claim => claim.Value)
            .ToHashSet(StringComparer.Ordinal);
    }
}
