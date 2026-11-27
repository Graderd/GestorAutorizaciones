using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace GestorAutorizaciones.Infraestructura.Cache;

public sealed partial class CacheDistribuidaTolerante(IDistributedCache interno, ILogger<CacheDistribuidaTolerante> registro, TimeProvider reloj) : IDistributedCache, IDisposable
{
    public static readonly TimeSpan VENTANA_CORTOCIRCUITO = TimeSpan.FromSeconds(30);
    private const string ESPACIO_REDIS = "StackExchange.Redis";
    private const string ESPACIO_CACHE_REDIS = "Microsoft.Extensions.Caching.StackExchangeRedis";

    private long _abiertoHastaTicks;

    public void Dispose()
    {
        (interno as IDisposable)?.Dispose();
    }

    public byte[]? Get(string key)
    {
        return Ejecutar(() => interno.Get(key), null, nameof(Get));
    }

    public Task<byte[]?> GetAsync(string key, CancellationToken token = default)
    {
        return EjecutarAsync(() => interno.GetAsync(key, token), null, nameof(GetAsync));
    }

    public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
    {
        Ejecutar(() =>
        {
            interno.Set(key, value, options);
            return true;
        }, false, nameof(Set));
    }

    public Task SetAsync(string key, byte[] value, DistributedCacheEntryOptions options, CancellationToken token = default)
    {
        return EjecutarAsync(async () =>
        {
            await interno.SetAsync(key, value, options, token);
            return true;
        }, false, nameof(SetAsync));
    }

    public void Refresh(string key)
    {
        Ejecutar(() =>
        {
            interno.Refresh(key);
            return true;
        }, false, nameof(Refresh));
    }

    public Task RefreshAsync(string key, CancellationToken token = default)
    {
        return EjecutarAsync(async () =>
        {
            await interno.RefreshAsync(key, token);
            return true;
        }, false, nameof(RefreshAsync));
    }

    public void Remove(string key)
    {
        Ejecutar(() =>
        {
            interno.Remove(key);
            return true;
        }, false, nameof(Remove));
    }

    public Task RemoveAsync(string key, CancellationToken token = default)
    {
        return EjecutarAsync(async () =>
        {
            await interno.RemoveAsync(key, token);
            return true;
        }, false, nameof(RemoveAsync));
    }

    private T Ejecutar<T>(Func<T> operacion, T valorAlFallar, string nombre)
    {
        if (CircuitoAbierto())
        {
            return valorAlFallar;
        }

        try
        {
            return operacion();
        }
        catch (Exception excepcion) when (EsFalloRedis(excepcion))
        {
            RegistrarFallo(excepcion, nombre);
            return valorAlFallar;
        }
    }

    private async Task<T> EjecutarAsync<T>(Func<Task<T>> operacion, T valorAlFallar, string nombre)
    {
        if (CircuitoAbierto())
        {
            return valorAlFallar;
        }

        try
        {
            return await operacion();
        }
        catch (Exception excepcion) when (EsFalloRedis(excepcion))
        {
            RegistrarFallo(excepcion, nombre);
            return valorAlFallar;
        }
    }

    private static bool EsFalloRedis(Exception excepcion)
    {
        if (excepcion is RedisConnectionException or RedisTimeoutException)
        {
            return true;
        }

        if (excepcion is not (ObjectDisposedException or TimeoutException))
        {
            return false;
        }

        var espacio = excepcion.TargetSite?.DeclaringType?.Namespace;
        return espacio is not null
            && (espacio.StartsWith(ESPACIO_REDIS, StringComparison.Ordinal)
                || espacio.StartsWith(ESPACIO_CACHE_REDIS, StringComparison.Ordinal));
    }

    private bool CircuitoAbierto()
    {
        return reloj.GetUtcNow().UtcTicks < Interlocked.Read(ref _abiertoHastaTicks);
    }

    private void RegistrarFallo(Exception excepcion, string operacion)
    {
        Interlocked.Exchange(ref _abiertoHastaTicks, (reloj.GetUtcNow() + VENTANA_CORTOCIRCUITO).UtcTicks);
        RegistrarRedisNoDisponible(registro, operacion, excepcion.Message);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Redis no disponible durante {Operacion}; se continua solo con cache local. Detalle: {Detalle}")]
    private static partial void RegistrarRedisNoDisponible(ILogger logger, string operacion, string detalle);
}
