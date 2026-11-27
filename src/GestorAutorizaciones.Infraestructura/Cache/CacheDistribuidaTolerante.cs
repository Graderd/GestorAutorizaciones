using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace GestorAutorizaciones.Infraestructura.Cache;

public sealed partial class CacheDistribuidaTolerante(IDistributedCache interno, ILogger<CacheDistribuidaTolerante> registro) : IDistributedCache
{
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
        try
        {
            return operacion();
        }
        catch (Exception excepcion) when (excepcion is RedisConnectionException or RedisTimeoutException)
        {
            RegistrarFallo(excepcion, nombre);
            return valorAlFallar;
        }
    }

    private async Task<T> EjecutarAsync<T>(Func<Task<T>> operacion, T valorAlFallar, string nombre)
    {
        try
        {
            return await operacion();
        }
        catch (Exception excepcion) when (excepcion is RedisConnectionException or RedisTimeoutException)
        {
            RegistrarFallo(excepcion, nombre);
            return valorAlFallar;
        }
    }

    private void RegistrarFallo(Exception excepcion, string operacion)
    {
        RegistrarRedisNoDisponible(registro, operacion, excepcion.Message);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Redis no disponible durante {Operacion}; se continua solo con cache local. Detalle: {Detalle}")]
    private static partial void RegistrarRedisNoDisponible(ILogger logger, string operacion, string detalle);
}
