using GestorAutorizaciones.Aplicacion.Comportamientos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;

public record ActualizarAutorizacionComando(
    Guid Id,
    Guid IdPrestador,
    Guid IdIntermediario,
    List<DetalleSolicitudDto> Detalles,
    byte[] VersionFila) : IRequest<AutorizacionDto>, IComandoTransaccional, IConDetallesSolicitud;
