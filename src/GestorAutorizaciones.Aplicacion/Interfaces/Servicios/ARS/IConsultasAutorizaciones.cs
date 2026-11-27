using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;

namespace GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;

public interface IConsultasAutorizaciones
{
    Task<RespuestaPaginacionBase<AutorizacionListadoDto>> ListarAsync(FiltroAutorizacionesDto filtro, CancellationToken cancelacion);

    Task<AutorizacionDto?> ObtenerPorIdAsync(Guid id, CancellationToken cancelacion);
}
