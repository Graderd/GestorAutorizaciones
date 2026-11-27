using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Seguridad;

public class ServicioPermisos(IDbContextFactory<ContextoAplicacion> fabricaContextos, HybridCache cache) : IServicioPermisos
{
    public const string PREFIJO_CLAVE = "permisos-rol:";

    private static readonly HybridCacheEntryOptions _opcionesCache = new()
    {
        Expiration = TimeSpan.FromMinutes(10),
        LocalCacheExpiration = TimeSpan.FromMinutes(10)
    };

    public async Task<IReadOnlySet<string>> ObtenerPermisosDeRolesAsync(IEnumerable<string> roles, CancellationToken cancelacion)
    {
        var permisos = new HashSet<string>(StringComparer.Ordinal);
        foreach (var rol in roles.Distinct(StringComparer.Ordinal))
        {
            var delRol = await cache.GetOrCreateAsync(
                $"{PREFIJO_CLAVE}{rol}",
                async token => await LeerPermisosAsync(rol, token),
                _opcionesCache,
                cancellationToken: cancelacion);
            permisos.UnionWith(delRol);
        }

        return permisos;
    }

    private async Task<string[]> LeerPermisosAsync(string rol, CancellationToken cancelacion)
    {
        await using var contexto = await fabricaContextos.CreateDbContextAsync(cancelacion);
        return await (
            from claim in contexto.Set<IdentityRoleClaim<Guid>>().AsNoTracking()
            join r in contexto.Roles.AsNoTracking() on claim.RoleId equals r.Id
            where r.Name == rol && claim.ClaimType == TiposClaims.PERMISO && claim.ClaimValue != null
            select claim.ClaimValue!)
            .Distinct()
            .ToArrayAsync(cancelacion);
    }
}
