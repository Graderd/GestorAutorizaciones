using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public record ListarTiposPrestadoresConsulta : IRequest<List<CatalogoDto>>;
