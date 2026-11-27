using GestorAutorizaciones.Infraestructura.Mensajeria;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Salud;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroObservabilidad
{
    public const string NOMBRE_SERVICIO = "gestor-autorizaciones";
    public const string SECCION_OTLP = "Otlp";
    public const string ETIQUETA_LISTO = "listo";
    public const string RUTA_VIVO = "/salud/vivo";
    public const string RUTA_LISTO = "/salud/listo";
    private const string FUENTE_MASSTRANSIT = "MassTransit";
    private const string FUENTE_MONGO = "MongoDB.Driver.Core.Extensions.DiagnosticSources";
    private static readonly TimeSpan TIEMPO_LIMITE_VERIFICACION = TimeSpan.FromSeconds(3);
    private const string PREFIJO_SALUD = "/salud";

    public static IServiceCollection AgregarObservabilidad(this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddLogging(registro =>
        {
            registro.Configure(opciones => opciones.ActivityTrackingOptions =
                ActivityTrackingOptions.TraceId | ActivityTrackingOptions.SpanId | ActivityTrackingOptions.ParentId);
            registro.AddJsonConsole(opciones =>
            {
                opciones.IncludeScopes = true;
                opciones.UseUtcTimestamp = true;
                opciones.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ ";
            });
        });

        var endpoint = configuracion[$"{SECCION_OTLP}:Endpoint"];
        var telemetria = servicios.AddOpenTelemetry()
            .ConfigureResource(recurso => recurso.AddService(NOMBRE_SERVICIO))
            .WithTracing(trazas => trazas
                .AddAspNetCoreInstrumentation(opciones =>
                    opciones.Filter = contexto => !contexto.Request.Path.StartsWithSegments(PREFIJO_SALUD))
                .AddHttpClientInstrumentation()
                .AddSqlClientInstrumentation()
                .AddSource(FUENTE_MASSTRANSIT)
                .AddSource(FUENTE_MONGO))
            .WithMetrics(metricas => metricas
                .AddAspNetCoreInstrumentation()
                .AddRuntimeInstrumentation());
        if (!string.IsNullOrWhiteSpace(endpoint))
        {
            telemetria.UseOtlpExporter(OtlpExportProtocol.Grpc, new Uri(endpoint));
        }

        servicios.AgregarVerificacionesSalud(configuracion);
        return servicios;
    }

    public static WebApplication UsarSalud(this WebApplication aplicacion)
    {
        aplicacion.MapHealthChecks(RUTA_VIVO, new HealthCheckOptions
        {
            Predicate = _ => false,
            ResponseWriter = EscritorRespuestaSalud.EscribirAsync
        }).AllowAnonymous().DisableRateLimiting();
        aplicacion.MapHealthChecks(RUTA_LISTO, new HealthCheckOptions
        {
            Predicate = registro => registro.Tags.Contains(ETIQUETA_LISTO),
            ResponseWriter = EscritorRespuestaSalud.EscribirAsync
        }).AllowAnonymous().DisableRateLimiting();

        return aplicacion;
    }

    private static Task<IConnection> CrearConexionRabbitAsync(IServiceProvider proveedor)
    {
        return proveedor.GetRequiredService<ConexionRabbitSalud>().ObtenerAsync();
    }

    private static void AgregarVerificacionesSalud(this IServiceCollection servicios, IConfiguration configuracion)
    {
        string[] etiquetas = [ETIQUETA_LISTO];
        var tiempoLimite = TIEMPO_LIMITE_VERIFICACION;
        var constructor = servicios.AddHealthChecks();
        constructor.AddSqlServer(
            proveedor => proveedor.GetRequiredService<IConfiguration>().GetConnectionString(RegistroPersistencia.NOMBRE_CADENA_CONEXION)!,
            name: "sqlserver",
            tags: etiquetas, timeout: tiempoLimite);

        if (string.IsNullOrWhiteSpace(configuracion[$"{OpcionesMongo.SECCION}:CadenaConexion"]))
        {
            constructor.AddCheck<VerificacionNoConfigurada>("mongodb", tags: etiquetas, timeout: tiempoLimite);
        }
        else
        {
            constructor.AddMongoDb(proveedor => proveedor.GetRequiredService<ContextoMongo>().Cliente, name: "mongodb", tags: etiquetas, timeout: tiempoLimite);
        }

        var hostRabbit = configuracion["RabbitMq:Host"];
        if (string.IsNullOrWhiteSpace(hostRabbit))
        {
            constructor.AddCheck<VerificacionNoConfigurada>("rabbitmq", tags: etiquetas, timeout: tiempoLimite);
        }
        else
        {
            servicios.AddSingleton<ConexionRabbitSalud>();
            constructor.AddRabbitMQ(CrearConexionRabbitAsync, name: "rabbitmq", tags: etiquetas, timeout: tiempoLimite);
        }

        var cadenaRedis = configuracion[$"{RegistroServicios.SECCION_REDIS}:CadenaConexion"];
        if (string.IsNullOrWhiteSpace(cadenaRedis))
        {
            constructor.AddCheck<VerificacionNoConfigurada>("redis", tags: etiquetas, timeout: tiempoLimite);
        }
        else
        {
            constructor.AddRedis(RegistroServicios.CrearOpcionesRedis(cadenaRedis).ToString(includePassword: true), name: "redis", tags: etiquetas, timeout: tiempoLimite);
        }
    }
}
