using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Constantes.Permisos.ARS;
using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Seguridad;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Persistencia;

[Collection("Sql")]
public sealed class ServicioPermisosPruebas(ContenedorSqlFixture fixture)
{
    [Fact]
    public async Task Lee_permisos_con_un_contexto_propio_de_la_fabrica()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var rol = new Rol { Id = Guid.NewGuid(), Name = "Digitador", NormalizedName = "DIGITADOR" };
        contexto.Roles.Add(rol);
        contexto.Set<IdentityRoleClaim<Guid>>().Add(new IdentityRoleClaim<Guid>
        {
            RoleId = rol.Id,
            ClaimType = TiposClaims.PERMISO,
            ClaimValue = PermisosAutorizaciones.CREAR
        });
        await contexto.SaveChangesAsync();
        using var proveedor = new ServiceCollection().AddHybridCache().Services.BuildServiceProvider();
        var servicio = new ServicioPermisos(
            new FabricaContextoPruebas(contexto.Database.GetConnectionString()!),
            proveedor.GetRequiredService<HybridCache>());

        var permisos = await servicio.ObtenerPermisosDeRolesAsync(["Digitador"], CancellationToken.None);

        permisos.ShouldBe([PermisosAutorizaciones.CREAR]);
    }
}
