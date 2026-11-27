using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;

public interface IConDetallesSolicitud
{
    List<DetalleSolicitudDto> Detalles { get; }
}
