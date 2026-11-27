using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public class ListarContratantesManejador(IConsultasCatalogos consultas) : IRequestHandler<ListarContratantesConsulta, RespuestaPaginacionBase<ContratanteDto>>
{
    public Task<RespuestaPaginacionBase<ContratanteDto>> Handle(ListarContratantesConsulta request, CancellationToken cancellationToken)
    {
        return consultas.ListarContratantesAsync(request.Filtro, cancellationToken);
    }
}
