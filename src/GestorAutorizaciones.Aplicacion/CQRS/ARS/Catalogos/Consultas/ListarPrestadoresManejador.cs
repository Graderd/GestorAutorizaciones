using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public class ListarPrestadoresManejador(IConsultasCatalogos consultas) : IRequestHandler<ListarPrestadoresConsulta, RespuestaPaginacionBase<PrestadorDto>>
{
    public Task<RespuestaPaginacionBase<PrestadorDto>> Handle(ListarPrestadoresConsulta request, CancellationToken cancellationToken)
    {
        return consultas.ListarPrestadoresAsync(request.Filtro, cancellationToken);
    }
}
