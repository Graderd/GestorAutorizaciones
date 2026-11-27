using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public class ListarServiciosManejador(IConsultasCatalogos consultas) : IRequestHandler<ListarServiciosConsulta, RespuestaPaginacionBase<ServicioDto>>
{
    public Task<RespuestaPaginacionBase<ServicioDto>> Handle(ListarServiciosConsulta request, CancellationToken cancellationToken)
    {
        return consultas.ListarServiciosAsync(request.Filtro, request.IdTipoServicio, cancellationToken);
    }
}
