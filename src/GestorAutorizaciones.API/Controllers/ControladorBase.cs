using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Infraestructura.Interceptores;
using Microsoft.AspNetCore.Mvc;

namespace GestorAutorizaciones.API.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class ControladorBase : ControllerBase
{
    protected ActionResult Respuesta<T>(T datos, int codigo = StatusCodes.Status200OK, string? mensaje = null)
    {
        return StatusCode(codigo, Envolver(datos, codigo, mensaje));
    }

    protected RespuestaApiBase<T> Envolver<T>(T datos, int codigo = StatusCodes.Status200OK, string? mensaje = null)
    {
        return new RespuestaApiBase<T>(datos, codigo, mensaje, null, ConstructorRespuestasError.ObtenerTraceId(HttpContext));
    }

    protected void EstablecerETag(string version)
    {
        Response.Headers.ETag = $"\"{version}\"";
    }
}
