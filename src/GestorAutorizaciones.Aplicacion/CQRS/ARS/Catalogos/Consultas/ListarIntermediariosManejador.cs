using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public class ListarIntermediariosManejador(IConsultasCatalogos consultas) : IRequestHandler<ListarIntermediariosConsulta, RespuestaPaginacionBase<IntermediarioDto>>
{
    public Task<RespuestaPaginacionBase<IntermediarioDto>> Handle(ListarIntermediariosConsulta request, CancellationToken cancellationToken)
    {
        return consultas.ListarIntermediariosAsync(request.Filtro, cancellationToken);
    }
}
