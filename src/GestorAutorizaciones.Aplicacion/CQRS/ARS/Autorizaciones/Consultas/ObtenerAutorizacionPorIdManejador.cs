using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Excepciones;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Consultas;

public class ObtenerAutorizacionPorIdManejador(IConsultasAutorizaciones consultas)
    : IRequestHandler<ObtenerAutorizacionPorIdConsulta, AutorizacionDto>
{
    public async Task<AutorizacionDto> Handle(ObtenerAutorizacionPorIdConsulta request, CancellationToken cancellationToken)
    {
        return await consultas.ObtenerPorIdAsync(request.Id, cancellationToken)
            ?? throw new ExcepcionNoEncontrado(MensajesValidacion.AUTORIZACION_NO_EXISTE);
    }
}
