namespace GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;

public record ResultadoInicioSesion(bool Exitoso, bool Bloqueado, Guid IdUsuario, string NombreUsuario, IList<string> Roles)
{
    public static ResultadoInicioSesion Fallido(bool bloqueado = false) => new(false, bloqueado, Guid.Empty, string.Empty, []);
}

public interface IServicioInicioSesion
{
    Task<ResultadoInicioSesion> ValidarCredencialesAsync(string nombreUsuario, string contrasenia, CancellationToken cancelacion);
}
