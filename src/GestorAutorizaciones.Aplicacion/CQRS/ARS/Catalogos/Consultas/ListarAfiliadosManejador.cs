using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public class ListarAfiliadosManejador(IConsultasCatalogos consultas) : IRequestHandler<ListarAfiliadosConsulta, RespuestaPaginacionBase<AfiliadoDto>>
{
    public Task<RespuestaPaginacionBase<AfiliadoDto>> Handle(ListarAfiliadosConsulta request, CancellationToken cancellationToken)
    {
        return consultas.ListarAfiliadosAsync(request.Filtro, cancellationToken);
    }
}
