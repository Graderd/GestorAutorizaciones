using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;

namespace GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;

public interface IConsultasCatalogos
{
    Task<RespuestaPaginacionBase<AfiliadoDto>> ListarAfiliadosAsync(FiltroCatalogoDto filtro, CancellationToken cancelacion);

    Task<RespuestaPaginacionBase<PrestadorDto>> ListarPrestadoresAsync(FiltroCatalogoDto filtro, CancellationToken cancelacion);

    Task<RespuestaPaginacionBase<IntermediarioDto>> ListarIntermediariosAsync(FiltroCatalogoDto filtro, CancellationToken cancelacion);

    Task<RespuestaPaginacionBase<ContratanteDto>> ListarContratantesAsync(FiltroCatalogoDto filtro, CancellationToken cancelacion);

    Task<RespuestaPaginacionBase<ServicioDto>> ListarServiciosAsync(FiltroCatalogoDto filtro, Guid? idTipoServicio, CancellationToken cancelacion);

    Task<List<CatalogoDto>> ListarTiposPrestadoresAsync(CancellationToken cancelacion);

    Task<List<CatalogoDto>> ListarTiposServiciosAsync(CancellationToken cancelacion);
}
