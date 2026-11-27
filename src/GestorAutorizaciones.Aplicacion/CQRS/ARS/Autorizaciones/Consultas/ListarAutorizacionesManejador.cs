using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Consultas;

public class ListarAutorizacionesManejador(IConsultasAutorizaciones consultas)
    : IRequestHandler<ListarAutorizacionesConsulta, RespuestaPaginacionBase<AutorizacionListadoDto>>
{
    public Task<RespuestaPaginacionBase<AutorizacionListadoDto>> Handle(ListarAutorizacionesConsulta request, CancellationToken cancellationToken)
    {
        return consultas.ListarAsync(request.Filtro, cancellationToken);
    }
}
