using System.Diagnostics;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Dominio.Constantes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;

namespace GestorAutorizaciones.Infraestructura.Interceptores;

public static class ConstructorRespuestasError
{
    public static string ObtenerTraceId(HttpContext contexto)
    {
        return Activity.Current?.TraceId.ToString() ?? contexto.TraceIdentifier;
    }

    public static RespuestaApiBase<object> Crear(
        HttpContext contexto,
        int codigo,
        string mensaje,
        IReadOnlyDictionary<string, string[]>? errores = null)
    {
        var erroresNormalizados = errores is null ? null : NormalizadorClavesErrores.Normalizar(errores);
        return new RespuestaApiBase<object>(null, codigo, mensaje, erroresNormalizados, ObtenerTraceId(contexto));
    }

    public static async Task EscribirPorCodigoAsync(HttpContext contexto)
    {
        var codigo = contexto.Response.StatusCode;
        var mensaje = codigo switch
        {
            StatusCodes.Status401Unauthorized => MensajesValidacion.NO_AUTENTICADO,
            StatusCodes.Status403Forbidden => MensajesValidacion.ACCESO_DENEGADO,
            StatusCodes.Status404NotFound => MensajesValidacion.RECURSO_NO_ENCONTRADO,
            _ => ReasonPhrases.GetReasonPhrase(codigo)
        };
        await contexto.Response.WriteAsJsonAsync(Crear(contexto, codigo, mensaje), contexto.RequestAborted);
    }
}
