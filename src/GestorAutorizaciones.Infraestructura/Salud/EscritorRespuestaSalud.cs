using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace GestorAutorizaciones.Infraestructura.Salud;

public static class EscritorRespuestaSalud
{
    public static Task EscribirAsync(HttpContext contexto, HealthReport reporte)
    {
        contexto.Response.ContentType = "application/json; charset=utf-8";
        var cuerpo = new
        {
            estado = reporte.Status.ToString(),
            duracionMs = reporte.TotalDuration.TotalMilliseconds,
            entradas = reporte.Entries.Select(entrada => new
            {
                nombre = entrada.Key,
                estado = entrada.Value.Status.ToString(),
                duracionMs = entrada.Value.Duration.TotalMilliseconds,
                descripcion = entrada.Value.Status == HealthStatus.Healthy ? entrada.Value.Description : null,
                error = entrada.Value.Exception?.GetType().Name
            })
        };
        return contexto.Response.WriteAsync(JsonSerializer.Serialize(cuerpo, _opciones), contexto.RequestAborted);
    }

    private static readonly JsonSerializerOptions _opciones = new(JsonSerializerDefaults.Web);
}
