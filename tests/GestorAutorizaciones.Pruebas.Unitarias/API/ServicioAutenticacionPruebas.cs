using System.Security.Claims;
using GestorAutorizaciones.API.Servicios;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;
using GestorAutorizaciones.Dominio.Constantes.Permisos.ARS;
using GestorAutorizaciones.Dominio.Constantes.Permisos.Maestro;
using GestorAutorizaciones.Infraestructura.Interceptores;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.API;

public class ServicioAutenticacionPruebas
{
    private readonly IServicioPermisos _servicioPermisos = Substitute.For<IServicioPermisos>();

    private ServicioAutenticacion Crear(bool autenticado, IReadOnlySet<string>? permisosEnItems, params string[] roles)
    {
        var identidad = autenticado
            ? new ClaimsIdentity(roles.Select(rol => new Claim(ClaimTypes.Role, rol)), "prueba")
            : new ClaimsIdentity();
        var servicios = new ServiceCollection().AddSingleton(_servicioPermisos).BuildServiceProvider();
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(identidad), RequestServices = servicios };
        if (permisosEnItems is not null)
        {
            http.Items[ManejadorPermisos.CLAVE_ITEMS_PERMISOS] = permisosEnItems;
        }

        var accesor = Substitute.For<IHttpContextAccessor>();
        accesor.HttpContext.Returns(http);
        return new ServicioAutenticacion(accesor);
    }

    [Fact]
    public void Con_permiso_en_items_devuelve_true()
    {
        var servicio = Crear(true, new HashSet<string> { PermisosAutorizaciones.VER });

        servicio.TienePermiso(PermisosAutorizaciones.VER).ShouldBeTrue();
        servicio.TienePermiso([PermisosAutorizaciones.CREAR, PermisosAutorizaciones.VER]).ShouldBeTrue();
    }

    [Fact]
    public void Sin_permiso_devuelve_false()
    {
        var servicio = Crear(true, new HashSet<string> { PermisosAutorizaciones.VER });

        servicio.TienePermiso(PermisosAutorizaciones.INACTIVAR).ShouldBeFalse();
        servicio.TienePermiso([PermisosAutorizaciones.CREAR, PermisosAutorizaciones.EDITAR]).ShouldBeFalse();
    }

    [Fact]
    public void Maestro_tiene_cualquier_permiso_en_ambas_sobrecargas()
    {
        var servicio = Crear(true, new HashSet<string> { PermisosMaestro.VER });

        servicio.TienePermiso(PermisosAutorizaciones.INACTIVAR).ShouldBeTrue();
        servicio.TienePermiso([PermisosAutorizaciones.CREAR, PermisosAutorizaciones.EDITAR]).ShouldBeTrue();
        servicio.EsUsuarioMaestro.ShouldBeTrue();
    }

    [Fact]
    public void Fuera_del_pipeline_de_autorizacion_resuelve_permisos_por_roles()
    {
        _servicioPermisos.ObtenerPermisosDeRolesAsync(Arg.Any<IEnumerable<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlySet<string>>(new HashSet<string> { PermisosAutorizaciones.EDITAR }));
        var servicio = Crear(true, null, "Digitador");

        servicio.TienePermiso(PermisosAutorizaciones.EDITAR).ShouldBeTrue();
        servicio.TienePermiso(PermisosAutorizaciones.INACTIVAR).ShouldBeFalse();
        _servicioPermisos.Received(1).ObtenerPermisosDeRolesAsync(
            Arg.Is<IEnumerable<string>>(r => r.Single() == "Digitador"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Sin_autenticar_no_tiene_permisos()
    {
        var servicio = Crear(false, new HashSet<string> { PermisosMaestro.VER });

        servicio.TienePermiso(PermisosAutorizaciones.VER).ShouldBeFalse();
        servicio.EsUsuarioMaestro.ShouldBeFalse();
    }
}
