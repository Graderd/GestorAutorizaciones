using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Interceptores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroValidaciones
{
    private const string PREFIJO_RUTA_JSON = "$.";

    public static IServiceCollection AgregarValidaciones(this IServiceCollection servicios)
    {
        servicios.PostConfigure<ApiBehaviorOptions>(opciones =>
            opciones.InvalidModelStateResponseFactory = contexto =>
            {
                var cuerpo = ConstructorRespuestasError.Crear(
                    contexto.HttpContext,
                    StatusCodes.Status400BadRequest,
                    MensajesValidacion.SOLICITUD_MAL_FORMADA,
                    ExtraerErrores(contexto.ModelState));
                return new BadRequestObjectResult(cuerpo);
            });

        return servicios;
    }

    public static Dictionary<string, string[]> ExtraerErrores(ModelStateDictionary estado)
    {
        return estado
            .Where(entrada => entrada.Value is { Errors.Count: > 0 })
            .GroupBy(entrada => NormalizarClave(entrada.Key))
            .ToDictionary(
                grupo => grupo.Key,
                grupo => grupo
                    .SelectMany(entrada => entrada.Value!.Errors)
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage) ? MensajesValidacion.SOLICITUD_MAL_FORMADA : error.ErrorMessage)
                    .Distinct()
                    .ToArray());
    }

    private static string NormalizarClave(string clave)
    {
        if (string.IsNullOrWhiteSpace(clave) || clave == "$")
        {
            return ExcepcionValidacion.CLAVE_GENERAL;
        }

        return clave.StartsWith(PREFIJO_RUTA_JSON, StringComparison.Ordinal) ? clave[PREFIJO_RUTA_JSON.Length..] : clave;
    }
}
