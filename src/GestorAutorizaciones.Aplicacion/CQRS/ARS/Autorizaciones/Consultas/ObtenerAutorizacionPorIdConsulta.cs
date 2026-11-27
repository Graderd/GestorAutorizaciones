using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Consultas;

public record ObtenerAutorizacionPorIdConsulta(Guid Id) : IRequest<AutorizacionDto>;
