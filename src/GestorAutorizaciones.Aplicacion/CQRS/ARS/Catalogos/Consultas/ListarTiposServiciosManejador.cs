using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public class ListarTiposServiciosManejador(IConsultasCatalogos consultas) : IRequestHandler<ListarTiposServiciosConsulta, List<CatalogoDto>>
{
    public Task<List<CatalogoDto>> Handle(ListarTiposServiciosConsulta request, CancellationToken cancellationToken)
    {
        return consultas.ListarTiposServiciosAsync(cancellationToken);
    }
}
