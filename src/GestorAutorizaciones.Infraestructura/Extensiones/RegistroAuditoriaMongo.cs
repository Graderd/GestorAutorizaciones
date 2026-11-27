using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Retry;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroAuditoriaMongo
{
    private const int INTENTOS_TOTALES = 3;
    private static readonly TimeSpan _esperaInicial = TimeSpan.FromMilliseconds(200);

    public static IServiceCollection AgregarAuditoriaMongo(this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<OpcionesMongo>().Bind(configuracion.GetSection(OpcionesMongo.SECCION));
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
