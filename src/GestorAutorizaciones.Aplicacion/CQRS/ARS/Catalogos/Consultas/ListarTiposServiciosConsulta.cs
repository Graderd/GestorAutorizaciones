using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public record ListarTiposServiciosConsulta : IRequest<List<CatalogoDto>>;
