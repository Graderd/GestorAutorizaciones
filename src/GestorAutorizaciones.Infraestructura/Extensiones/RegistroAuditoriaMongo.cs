using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Interceptores;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Seguridad;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Polly;
using Polly.Retry;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroAuditoriaMongo
{
    private const int INTENTOS_TOTALES = 3;
    private const string MENSAJE_CLAVE_CIFRADO_REQUERIDA =
        "Cifrado:Clave es obligatoria fuera de Development y Pruebas mientras el registro de trafico http este habilitado.";
    private static readonly TimeSpan _esperaInicial = TimeSpan.FromMilliseconds(200);

    public static IServiceCollection AgregarAuditoriaMongo(this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<OpcionesMongo>().Bind(configuracion.GetSection(OpcionesMongo.SECCION));
        servicios.AddOptions<OpcionesTraficoHttp>().Bind(configuracion.GetSection(OpcionesTraficoHttp.SECCION));
        var traficoHabilitado = configuracion.GetValue(OpcionesTraficoHttp.SECCION + ":Habilitado", true);
        servicios.AddOptions<OpcionesCifrado>()
            .Bind(configuracion.GetSection(OpcionesCifrado.SECCION))
            .Validate<IHostEnvironment>(
                (opciones, entorno) => !traficoHabilitado
                    || !string.IsNullOrWhiteSpace(opciones.Clave)
                    || entorno.IsDevelopment()
                    || entorno.IsEnvironment(OpcionesCifrado.ENTORNO_PRUEBAS),
                MENSAJE_CLAVE_CIFRADO_REQUERIDA)
            .Validate(
                opciones => !traficoHabilitado
                    || string.IsNullOrWhiteSpace(opciones.Clave)
                    || OpcionesCifrado.TryLeerClave(opciones.Clave, out _),
                "La clave de cifrado debe ser base64 de 32 bytes.")
            .ValidateOnStart();
        servicios.AddSingleton<ContextoMongo>();
        servicios.AddSingleton<ColaAuditoria>();
        servicios.AddSingleton<IColaAuditoria>(proveedor => proveedor.GetRequiredService<ColaAuditoria>());
        servicios.AddResiliencePipeline(EscritorAuditoriaMongo.NOMBRE_PIPELINE, constructor =>
            constructor.AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = INTENTOS_TOTALES - 1,
                BackoffType = DelayBackoffType.Exponential,
                Delay = _esperaInicial,
                UseJitter = true
            }));
        servicios.AddHostedService<EscritorAuditoriaMongo>();

        return servicios;
    }
}
