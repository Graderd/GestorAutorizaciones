using GestorAutorizaciones.Aplicacion.DTOS.Seguridad;

namespace GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;

public interface IServicioTokens
{
    TokenDto Generar(Guid idUsuario, string nombreUsuario, IEnumerable<string> roles);
}
