using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public record ListarIntermediariosConsulta(FiltroCatalogoDto Filtro) : IRequest<RespuestaPaginacionBase<IntermediarioDto>>, IConFiltroCatalogo;
