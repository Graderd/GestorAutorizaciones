using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Infraestructura.Interceptores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroValidaciones
{
    public static IServiceCollection AgregarValidaciones(this IServiceCollection servicios)
    {
        servicios.PostConfigure<ApiBehaviorOptions>(opciones =>
        {
            opciones.SuppressMapClientErrors = true;
            opciones.InvalidModelStateResponseFactory = contexto =>
            {
                var cuerpo = ConstructorRespuestasError.Crear(
                    contexto.HttpContext,
                    StatusCodes.Status400BadRequest,
                    MensajesValidacion.SOLICITUD_MAL_FORMADA,
                    ExtraerErrores(contexto.ModelState));
                return new BadRequestObjectResult(cuerpo);
            };
        });

        return servicios;
    }

    public static Dictionary<string, string[]> ExtraerErrores(ModelStateDictionary estado)
    {
        return estado
            .Where(entrada => entrada.Value is { Errors.Count: > 0 })
            .ToDictionary(
                entrada => entrada.Key,
                entrada => entrada.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage) ? MensajesValidacion.SOLICITUD_MAL_FORMADA : error.ErrorMessage)
                    .ToArray());
    }
}
