using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;
using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using Microsoft.AspNetCore.Identity;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Seguridad;

public class ServicioInicioSesion(
    UserManager<Usuario> administradorUsuarios,
    SignInManager<Usuario> administradorInicioSesion,
    IPasswordHasher<Usuario> verificadorContrasenias) : IServicioInicioSesion
{
    private const string CONTRASENIA_FICTICIA = "Ficticia#2026-sin-uso";

    private static readonly string _hashFicticio = new PasswordHasher<Usuario>().HashPassword(new Usuario(), CONTRASENIA_FICTICIA);

    public async Task<ResultadoInicioSesion> ValidarCredencialesAsync(string nombreUsuario, string contrasenia, CancellationToken cancelacion)
    {
        var usuario = await administradorUsuarios.FindByNameAsync(nombreUsuario);
        if (usuario is null)
        {
            return RechazarConCostoEquivalente(contrasenia, false);
        }

        var resultado = await administradorInicioSesion.CheckPasswordSignInAsync(usuario, contrasenia, lockoutOnFailure: true);
        if (resultado.IsLockedOut)
        {
            return RechazarConCostoEquivalente(contrasenia, true);
        }

        if (!resultado.Succeeded || !usuario.Activo)
        {
            return ResultadoInicioSesion.Fallido();
        }

        var roles = await administradorUsuarios.GetRolesAsync(usuario);
        return new ResultadoInicioSesion(true, false, usuario.Id, usuario.UserName ?? nombreUsuario, roles);
    }

    private ResultadoInicioSesion RechazarConCostoEquivalente(string contrasenia, bool bloqueado)
    {
        verificadorContrasenias.VerifyHashedPassword(new Usuario(), _hashFicticio, contrasenia);
        return ResultadoInicioSesion.Fallido(bloqueado);
    }
}
