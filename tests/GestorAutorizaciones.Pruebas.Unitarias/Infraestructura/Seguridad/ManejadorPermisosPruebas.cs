using System.Security.Claims;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;
using GestorAutorizaciones.Dominio.Constantes.Permisos.ARS;
using GestorAutorizaciones.Dominio.Constantes.Permisos.Maestro;
using GestorAutorizaciones.Infraestructura.Interceptores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura.Seguridad;

public class ManejadorPermisosPruebas
{
    private static readonly string[] _rolesUnidos = ["Consultor", "Integrador"];

    private readonly IServicioPermisos _servicio = Substitute.For<IServicioPermisos>();
    private readonly DefaultHttpContext _http = new();

    private async Task<bool> EvaluarAsync(string permiso, string[] roles, params string[] permisosDelRol)
    {
        _servicio.ObtenerPermisosDeRolesAsync(Arg.Any<IEnumerable<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlySet<string>>(permisosDelRol.ToHashSet()));
        var accesor = Substitute.For<IHttpContextAccessor>();
        accesor.HttpContext.Returns(_http);
        var identidad = new ClaimsIdentity(roles.Select(rol => new Claim(ClaimTypes.Role, rol)), "prueba");
        var requisito = new RequisitoPermiso(permiso);
        var contexto = new AuthorizationHandlerContext([requisito], new ClaimsPrincipal(identidad), null);

        await new ManejadorPermisos(_servicio, accesor).HandleAsync(contexto);

        return contexto.HasSucceeded;
    }

    [Fact]
    public async Task Rol_con_permiso_cumple()
    {
        var cumple = await EvaluarAsync(PermisosAutorizaciones.VER, ["Digitador"], PermisosAutorizaciones.VER);

        cumple.ShouldBeTrue();
        _http.Items["Permisos"].ShouldBeAssignableTo<IReadOnlySet<string>>()!.ShouldContain(PermisosAutorizaciones.VER);
    }

    [Fact]
    public async Task Rol_sin_permiso_no_cumple()
    {
        var cumple = await EvaluarAsync(PermisosAutorizaciones.CREAR, ["Consultor"], PermisosAutorizaciones.VER);

        cumple.ShouldBeFalse();
    }

    [Fact]
    public async Task Maestro_cumple_todo()
    {
        var cumple = await EvaluarAsync(PermisosAutorizaciones.INACTIVAR, ["Administrador"], PermisosMaestro.VER);

        cumple.ShouldBeTrue();
    }

    [Fact]
    public async Task Varios_roles_se_unen()
    {
        var cumple = await EvaluarAsync(PermisosServicios.VER, ["Consultor", "Integrador"], PermisosAutorizaciones.VER, PermisosServicios.VER);

        cumple.ShouldBeTrue();
        await _servicio.Received(1).ObtenerPermisosDeRolesAsync(
            Arg.Is<IEnumerable<string>>(r => r.SequenceEqual(_rolesUnidos)),
            Arg.Any<CancellationToken>());
    }
}
