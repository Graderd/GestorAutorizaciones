using System.Security.Claims;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;
using GestorAutorizaciones.Dominio.Constantes.Permisos.Maestro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace GestorAutorizaciones.Infraestructura.Interceptores;

public class ManejadorPermisos(IServicioPermisos servicioPermisos, IHttpContextAccessor accesor) : AuthorizationHandler<RequisitoPermiso>
{
    public const string CLAVE_ITEMS_PERMISOS = "Permisos";

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, RequisitoPermiso requirement)
    {
        var roles = context.User.FindAll(ClaimTypes.Role).Select(claim => claim.Value);
        var cancelacion = accesor.HttpContext?.RequestAborted ?? CancellationToken.None;
        var permisos = await servicioPermisos.ObtenerPermisosDeRolesAsync(roles, cancelacion);
        if (accesor.HttpContext is not null)
        {
            accesor.HttpContext.Items[CLAVE_ITEMS_PERMISOS] = permisos;
        }

        if (permisos.Contains(requirement.Permiso) || permisos.Contains(PermisosMaestro.VER))
        {
            context.Succeed(requirement);
        }
    }
}
