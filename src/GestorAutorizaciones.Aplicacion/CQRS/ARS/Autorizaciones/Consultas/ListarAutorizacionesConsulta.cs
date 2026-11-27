using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Consultas;

public record ListarAutorizacionesConsulta(FiltroAutorizacionesDto Filtro) : IRequest<RespuestaPaginacionBase<AutorizacionListadoDto>>;
