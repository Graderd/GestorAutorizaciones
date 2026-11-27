using GestorAutorizaciones.API.Modelos;
using GestorAutorizaciones.API.Servicios;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Consultas;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Dominio.Constantes.Permisos.ARS;
using GestorAutorizaciones.Infraestructura.Filtros;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestorAutorizaciones.API.Controllers;

[Authorize]
[Route("api/v1/autorizaciones")]
public class AutorizacionesController(ISender mediador) : ControladorBase
{
    private const string DESCRIPCION_IDEMPOTENCIA = "GUID generado por el cliente; un reintento con la misma clave y el mismo cuerpo devuelve la autorizacion existente.";
    private const string DESCRIPCION_IF_MATCH = "ETag de la autorizacion con el formato \"<version>\" o W/\"<version>\".";

    [HttpPost]
    [Authorize(Policy = PermisosAutorizaciones.CREAR)]
    [EncabezadoRequerido(LectorEncabezados.IDEMPOTENCY_KEY, DESCRIPCION_IDEMPOTENCIA, "uuid")]
    [ProducesResponseType<RespuestaApiBase<AutorizacionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaApiBase<AutorizacionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Crear([FromBody] CrearAutorizacionSolicitud solicitud, CancellationToken cancelacion)
    {
        var clave = LectorEncabezados.ObtenerClaveIdempotencia(Request);
        var resultado = await mediador.Send(
            new CrearAutorizacionComando(solicitud.IdAfiliado, solicitud.IdPrestador, solicitud.IdIntermediario, solicitud.Detalles, clave),
            cancelacion);
        var autorizacion = resultado.Autorizacion;
        EstablecerETag(autorizacion.Version);
        if (resultado.EsRepetida)
        {
            return Respuesta(autorizacion);
        }

        return CreatedAtAction(
            nameof(Obtener),
            new { id = autorizacion.Id },
            Envolver(autorizacion, StatusCodes.Status201Created));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermisosAutorizaciones.EDITAR)]
    [EncabezadoRequerido(LectorEncabezados.IF_MATCH, DESCRIPCION_IF_MATCH)]
    [ProducesResponseType<RespuestaApiBase<AutorizacionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Actualizar(Guid id, [FromBody] ActualizarAutorizacionSolicitud solicitud, CancellationToken cancelacion)
    {
        var version = LectorEncabezados.ObtenerVersion(Request);
        var autorizacion = await mediador.Send(
            new ActualizarAutorizacionComando(id, solicitud.IdPrestador, solicitud.IdIntermediario, solicitud.Detalles, version),
            cancelacion);
        EstablecerETag(autorizacion.Version);
        return Respuesta(autorizacion);
    }

    [HttpGet]
    [Authorize(Policy = PermisosAutorizaciones.VER)]
    [ProducesResponseType<RespuestaApiBase<RespuestaPaginacionBase<AutorizacionListadoDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Listar([FromQuery] ListarAutorizacionesSolicitud solicitud, CancellationToken cancelacion)
    {
        var pagina = await mediador.Send(new ListarAutorizacionesConsulta(solicitud.ConvertirAFiltro()), cancelacion);
        return Respuesta(pagina);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermisosAutorizaciones.VER)]
    [ProducesResponseType<RespuestaApiBase<AutorizacionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Obtener(Guid id, CancellationToken cancelacion)
    {
        var autorizacion = await mediador.Send(new ObtenerAutorizacionPorIdConsulta(id), cancelacion);
        EstablecerETag(autorizacion.Version);
        return Respuesta(autorizacion);
    }

    [HttpPost("{id:guid}/inactivacion")]
    [Authorize(Policy = PermisosAutorizaciones.INACTIVAR)]
    [EncabezadoRequerido(LectorEncabezados.IF_MATCH, DESCRIPCION_IF_MATCH)]
    [ProducesResponseType<RespuestaApiBase<AutorizacionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Inactivar(Guid id, [FromBody] InactivarAutorizacionSolicitud solicitud, CancellationToken cancelacion)
    {
        var version = LectorEncabezados.ObtenerVersion(Request);
        var autorizacion = await mediador.Send(new InactivarAutorizacionComando(id, solicitud.Motivo, version), cancelacion);
        EstablecerETag(autorizacion.Version);
        return Respuesta(autorizacion);
    }
}
