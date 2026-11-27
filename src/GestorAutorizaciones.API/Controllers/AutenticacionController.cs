using GestorAutorizaciones.API.Modelos;
using GestorAutorizaciones.Aplicacion.CQRS.Seguridad.Autenticacion.Comandos;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Aplicacion.DTOS.Seguridad;
using GestorAutorizaciones.Infraestructura.Extensiones;
using GestorAutorizaciones.Infraestructura.Filtros;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace GestorAutorizaciones.API.Controllers;

[AllowAnonymous]
[Route("api/v1/autenticacion")]
public class AutenticacionController(ISender mediador) : ControladorBase
{
    [HttpPost("iniciar-sesion")]
    [EncriptarSolicitud]
    [EnableRateLimiting(RegistroSeguridad.POLITICA_INICIO_SESION)]
    [ProducesResponseType<RespuestaApiBase<TokenDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaApiBase<object>>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult> IniciarSesion([FromBody] IniciarSesionSolicitud solicitud, CancellationToken cancelacion)
    {
        return Respuesta(await mediador.Send(new IniciarSesionComando(solicitud.NombreUsuario, solicitud.Contrasenia), cancelacion));
    }
}
