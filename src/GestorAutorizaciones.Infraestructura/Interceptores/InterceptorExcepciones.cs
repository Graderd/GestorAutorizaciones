using System.Globalization;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Excepciones;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace GestorAutorizaciones.Infraestructura.Interceptores;

public sealed partial class InterceptorExcepciones(RequestDelegate siguiente, ILogger<InterceptorExcepciones> registrador)
{
    public const int SEGUNDOS_REINTENTO = 5;

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await siguiente(contexto);
        }
        catch (OperationCanceledException) when (contexto.RequestAborted.IsCancellationRequested)
        {
            RegistrarCancelacion(contexto.Request.Method, contexto.Request.Path);
        }
        catch (Exception excepcion) when (!contexto.Response.HasStarted)
        {
            var error = Clasificar(excepcion);
            if (error.Codigo >= StatusCodes.Status500InternalServerError)
            {
                RegistrarError(excepcion, contexto.Request.Method, contexto.Request.Path, error.Codigo);
            }
            else
            {
                RegistrarRechazo(contexto.Request.Method, contexto.Request.Path, error.Codigo, error.Mensaje);
            }

            contexto.Response.Clear();
            contexto.Response.StatusCode = error.Codigo;
            if (error.Codigo == StatusCodes.Status503ServiceUnavailable)
            {
                contexto.Response.Headers.RetryAfter = SEGUNDOS_REINTENTO.ToString(CultureInfo.InvariantCulture);
            }

            await contexto.Response.WriteAsJsonAsync(
                ConstructorRespuestasError.Crear(contexto, error.Codigo, error.Mensaje, error.Errores),
                CancellationToken.None);
        }
    }

    private static ErrorClasificado Clasificar(Exception excepcion) => excepcion switch
    {
        ExcepcionValidacion validacion => new(StatusCodes.Status400BadRequest, validacion.Message, validacion.Errores),
        ExcepcionNoAutorizado => new(StatusCodes.Status401Unauthorized, MensajesValidacion.CREDENCIALES_INVALIDAS, null),
        ExcepcionNoEncontrado noEncontrado => new(StatusCodes.Status404NotFound, noEncontrado.Message, null),
        ExcepcionConflicto conflicto => new(StatusCodes.Status409Conflict, conflicto.Message, null),
        ExcepcionTransitoria transitoria => new(StatusCodes.Status503ServiceUnavailable, transitoria.Message, null),
        ExcepcionSistema sistema => new(StatusCodes.Status500InternalServerError, sistema.Message, null),
        BadHttpRequestException solicitudInvalida => new(solicitudInvalida.StatusCode, MensajesValidacion.SOLICITUD_MAL_FORMADA, null),
        _ => new(StatusCodes.Status500InternalServerError, MensajesValidacion.ERROR_INESPERADO, null)
    };

    [LoggerMessage(Level = LogLevel.Error, Message = "Error no controlado en {Metodo} {Ruta}; se responde {Codigo}")]
    private partial void RegistrarError(Exception excepcion, string metodo, PathString ruta, int codigo);

    [LoggerMessage(Level = LogLevel.Information, Message = "Solicitud {Metodo} {Ruta} rechazada con {Codigo}: {Mensaje}")]
    private partial void RegistrarRechazo(string metodo, PathString ruta, int codigo, string mensaje);

    [LoggerMessage(Level = LogLevel.Information, Message = "Solicitud {Metodo} {Ruta} cancelada por el cliente")]
    private partial void RegistrarCancelacion(string metodo, PathString ruta);

    private sealed record ErrorClasificado(int Codigo, string Mensaje, IReadOnlyDictionary<string, string[]>? Errores);
}
