using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;

namespace GestorAutorizaciones.API.Modelos;

public record CrearAutorizacionSolicitud(
    Guid IdAfiliado,
    Guid IdPrestador,
    Guid IdIntermediario,
    List<DetalleSolicitudDto> Detalles);
