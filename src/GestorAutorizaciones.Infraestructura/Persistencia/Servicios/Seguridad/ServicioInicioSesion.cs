using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;
using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using Microsoft.AspNetCore.Identity;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Seguridad;

public class ServicioInicioSesion(UserManager<Usuario> administradorUsuarios, SignInManager<Usuario> administradorInicioSesion) : IServicioInicioSesion
{
    public async Task<ResultadoInicioSesion> ValidarCredencialesAsync(string nombreUsuario, string contrasenia, CancellationToken cancelacion)
    {
        var usuario = await administradorUsuarios.FindByNameAsync(nombreUsuario);
        if (usuario is null || !usuario.Activo)
        {
            return ResultadoInicioSesion.Fallido();
        }

        var resultado = await administradorInicioSesion.CheckPasswordSignInAsync(usuario, contrasenia, lockoutOnFailure: true);
        if (!resultado.Succeeded)
        {
            return ResultadoInicioSesion.Fallido(resultado.IsLockedOut);
        }

        var roles = await administradorUsuarios.GetRolesAsync(usuario);
        return new ResultadoInicioSesion(true, false, usuario.Id, usuario.UserName ?? nombreUsuario, roles);
    }
}
