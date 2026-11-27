using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.ARS;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Cache;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroServicios
{
    public const string SECCION_REDIS = "Redis";
    private const int TIEMPO_CONEXION_REDIS_MS = 1000;
    private const int TIEMPO_COMANDO_REDIS_MS = 1000;

    public static ConfigurationOptions CrearOpcionesRedis(string cadena)
    {
        var conexion = ConfigurationOptions.Parse(cadena);
        conexion.AbortOnConnectFail = false;
        conexion.ConnectTimeout = TIEMPO_CONEXION_REDIS_MS;
        conexion.SyncTimeout = TIEMPO_COMANDO_REDIS_MS;
        conexion.AsyncTimeout = TIEMPO_COMANDO_REDIS_MS;
        return conexion;
    }

    public static IServiceCollection AgregarCacheDistribuida(this IServiceCollection servicios, IConfiguration configuracion)
    {
        var cadena = configuracion[$"{SECCION_REDIS}:CadenaConexion"];
        if (string.IsNullOrWhiteSpace(cadena))
        {
            return servicios;
        }

        servicios.TryAddSingleton(TimeProvider.System);

        servicios.AddStackExchangeRedisCache(opciones =>
        {
            opciones.ConfigurationOptions = CrearOpcionesRedis(cadena);
        });
        var original = servicios.Single(descriptor => descriptor.ServiceType == typeof(IDistributedCache));
        servicios.Remove(original);
        servicios.AddSingleton<IDistributedCache>(proveedor => new CacheDistribuidaTolerante(
            ActivatorUtilities.CreateInstance<RedisCache>(proveedor),
            proveedor.GetRequiredService<ILogger<CacheDistribuidaTolerante>>(),
            proveedor.GetRequiredService<TimeProvider>()));

        return servicios;
    }

    public static IServiceCollection AgregarServicios<TServicioAutenticacion>(this IServiceCollection servicios)
        where TServicioAutenticacion : class, IServicioAutenticacion
    {
        servicios.AddHttpContextAccessor();
        servicios.AddScoped<IServicioAutenticacion, TServicioAutenticacion>();
        servicios.AddScoped<ICalculadoraDistribucionMontos, CalculadoraDistribucionMontos>();
        servicios.AddScoped<IConsultasAutorizaciones, ConsultasAutorizaciones>();
        servicios.AddScoped<IConsultasCatalogos, ConsultasCatalogos>();
        servicios.AddSingleton<IServicioCifrado, ServicioCifrado>();

        return servicios;
    }
}
