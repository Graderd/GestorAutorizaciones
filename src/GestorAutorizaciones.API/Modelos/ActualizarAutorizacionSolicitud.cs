using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;

namespace GestorAutorizaciones.API.Modelos;

public record ActualizarAutorizacionSolicitud(
    Guid IdPrestador,
    Guid IdIntermediario,
    List<DetalleSolicitudDto> Detalles);
