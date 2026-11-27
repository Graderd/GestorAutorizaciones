using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public class ListarTiposPrestadoresManejador(IConsultasCatalogos consultas) : IRequestHandler<ListarTiposPrestadoresConsulta, List<CatalogoDto>>
{
    public Task<List<CatalogoDto>> Handle(ListarTiposPrestadoresConsulta request, CancellationToken cancellationToken)
    {
        return consultas.ListarTiposPrestadoresAsync(cancellationToken);
    }
}
