using GestorAutorizaciones.Aplicacion.Comportamientos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;

public record CrearAutorizacionComando(
    Guid IdAfiliado,
    Guid IdPrestador,
    Guid IdIntermediario,
    List<DetalleSolicitudDto> Detalles,
    Guid ClaveIdempotencia) : IRequest<ResultadoCreacionAutorizacion>, IComandoTransaccional, IConDetallesSolicitud;
