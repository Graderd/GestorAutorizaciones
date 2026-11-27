using GestorAutorizaciones.Aplicacion.DTOS.Seguridad;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Excepciones;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.Seguridad.Autenticacion.Comandos;

public class IniciarSesionManejador(IServicioInicioSesion servicioInicioSesion, IServicioTokens servicioTokens)
    : IRequestHandler<IniciarSesionComando, TokenDto>
{
    public async Task<TokenDto> Handle(IniciarSesionComando request, CancellationToken cancellationToken)
    {
        var resultado = await servicioInicioSesion.ValidarCredencialesAsync(request.NombreUsuario, request.Contrasenia, cancellationToken);
        if (!resultado.Exitoso)
        {
            throw new ExcepcionNoAutorizado(MensajesValidacion.CREDENCIALES_INVALIDAS);
        }

        return servicioTokens.Generar(resultado.IdUsuario, resultado.NombreUsuario, resultado.Roles);
    }
}
