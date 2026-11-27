using GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Dominio.Constantes.Permisos.ARS;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestorAutorizaciones.API.Controllers;

[Authorize]
[Route("api/v1")]
public class CatalogosController(ISender mediador) : ControladorBase
{
    [HttpGet("afiliados")]
    [Authorize(Policy = PermisosAfiliados.VER)]
    [ProducesResponseType<RespuestaApiBase<RespuestaPaginacionBase<AfiliadoDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ListarAfiliados([FromQuery] FiltroCatalogoDto filtro, CancellationToken cancelacion)
    {
        return Respuesta(await mediador.Send(new ListarAfiliadosConsulta(filtro), cancelacion));
    }

    [HttpGet("prestadores")]
    [Authorize(Policy = PermisosPrestadores.VER)]
    [ProducesResponseType<RespuestaApiBase<RespuestaPaginacionBase<PrestadorDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ListarPrestadores([FromQuery] FiltroCatalogoDto filtro, CancellationToken cancelacion)
    {
        return Respuesta(await mediador.Send(new ListarPrestadoresConsulta(filtro), cancelacion));
    }

    [HttpGet("intermediarios")]
    [Authorize(Policy = PermisosIntermediarios.VER)]
    [ProducesResponseType<RespuestaApiBase<RespuestaPaginacionBase<IntermediarioDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ListarIntermediarios([FromQuery] FiltroCatalogoDto filtro, CancellationToken cancelacion)
    {
        return Respuesta(await mediador.Send(new ListarIntermediariosConsulta(filtro), cancelacion));
    }

    [HttpGet("contratantes")]
    [Authorize(Policy = PermisosContratantes.VER)]
    [ProducesResponseType<RespuestaApiBase<RespuestaPaginacionBase<ContratanteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ListarContratantes([FromQuery] FiltroCatalogoDto filtro, CancellationToken cancelacion)
    {
        return Respuesta(await mediador.Send(new ListarContratantesConsulta(filtro), cancelacion));
    }

    [HttpGet("servicios")]
    [Authorize(Policy = PermisosServicios.VER)]
    [ProducesResponseType<RespuestaApiBase<RespuestaPaginacionBase<ServicioDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ListarServicios([FromQuery] FiltroCatalogoDto filtro, [FromQuery] Guid? idTipoServicio, CancellationToken cancelacion)
    {
        return Respuesta(await mediador.Send(new ListarServiciosConsulta(filtro, idTipoServicio), cancelacion));
    }

    [HttpGet("tipos-prestadores")]
    [Authorize(Policy = PermisosPrestadores.VER)]
    [ProducesResponseType<RespuestaApiBase<List<CatalogoDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult> ListarTiposPrestadores(CancellationToken cancelacion)
    {
        return Respuesta(await mediador.Send(new ListarTiposPrestadoresConsulta(), cancelacion));
    }

    [HttpGet("tipos-servicios")]
    [Authorize(Policy = PermisosServicios.VER)]
    [ProducesResponseType<RespuestaApiBase<List<CatalogoDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult> ListarTiposServicios(CancellationToken cancelacion)
    {
        return Respuesta(await mediador.Send(new ListarTiposServiciosConsulta(), cancelacion));
    }
}
