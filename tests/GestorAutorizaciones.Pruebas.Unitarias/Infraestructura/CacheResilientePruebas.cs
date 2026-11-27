using GestorAutorizaciones.Infraestructura.Cache;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using GestorAutorizaciones.Infraestructura.Extensiones;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shouldly;
using StackExchange.Redis;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura;

public sealed class CacheResilientePruebas : IDisposable
{
    private readonly IDistributedCache _interno = Substitute.For<IDistributedCache>();
    private readonly FakeTimeProvider _reloj = new();
    private readonly CacheDistribuidaTolerante _cache;

    public CacheResilientePruebas()
    {
        _cache = new CacheDistribuidaTolerante(_interno, NullLogger<CacheDistribuidaTolerante>.Instance, _reloj);
    }

    public void Dispose()
    {
        _cache.Dispose();
    }

    [Fact]
    public async Task Cache_tolerante_devuelve_null_si_redis_falla()
    {
        _interno.GetAsync("clave", Arg.Any<CancellationToken>())
            .ThrowsAsync(new RedisConnectionException(ConnectionFailureType.UnableToConnect, "caido"));
        _interno.Get("clave").Throws(new RedisConnectionException(ConnectionFailureType.UnableToConnect, "caido"));

        (await _cache.GetAsync("clave")).ShouldBeNull();
        _cache.Get("clave").ShouldBeNull();
    }

    [Fact]
    public async Task Cache_tolerante_ignora_escritura_y_borrado_si_redis_agota_el_tiempo()
    {
        var error = new RedisTimeoutException("tiempo agotado", CommandStatus.Unknown);
        _interno.SetAsync("clave", Arg.Any<byte[]>(), Arg.Any<DistributedCacheEntryOptions>(), Arg.Any<CancellationToken>()).ThrowsAsync(error);
        _interno.RemoveAsync("clave", Arg.Any<CancellationToken>()).ThrowsAsync(error);
        _interno.RefreshAsync("clave", Arg.Any<CancellationToken>()).ThrowsAsync(error);
        _interno.When(c => c.Set("clave", Arg.Any<byte[]>(), Arg.Any<DistributedCacheEntryOptions>())).Do(_ => throw error);
        _interno.When(c => c.Remove("clave")).Do(_ => throw error);
        _interno.When(c => c.Refresh("clave")).Do(_ => throw error);

        await Should.NotThrowAsync(() => _cache.SetAsync("clave", [1], new DistributedCacheEntryOptions()));
        await Should.NotThrowAsync(() => _cache.RemoveAsync("clave"));
        await Should.NotThrowAsync(() => _cache.RefreshAsync("clave"));
        Should.NotThrow(() => _cache.Set("clave", [1], new DistributedCacheEntryOptions()));
        Should.NotThrow(() => _cache.Remove("clave"));
        Should.NotThrow(() => _cache.Refresh("clave"));
    }

    [Fact]
    public async Task Cache_tolerante_devuelve_el_valor_cuando_redis_responde()
    {
        _interno.GetAsync("clave", Arg.Any<CancellationToken>()).Returns(new byte[] { 7 });

        (await _cache.GetAsync("clave")).ShouldBe(new byte[] { 7 });
    }

    [Fact]
    public async Task Cache_tolerante_no_oculta_otras_excepciones()
    {
        _interno.GetAsync("clave", Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException());

        await Should.ThrowAsync<InvalidOperationException>(() => _cache.GetAsync("clave"));
    }

    [Fact]
    public async Task Registro_con_redis_inalcanzable_degrada_a_miss_sin_excepcion()
    {
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Redis:CadenaConexion"] = "127.0.0.1:1,connectTimeout=300,syncTimeout=300" })
            .Build();
        var servicios = new ServiceCollection();
        servicios.AddLogging();
        servicios.AgregarCacheDistribuida(configuracion);
        await using var proveedor = servicios.BuildServiceProvider();

        var cache = proveedor.GetRequiredService<IDistributedCache>();

        cache.ShouldBeOfType<CacheDistribuidaTolerante>();
        (await cache.GetAsync("clave")).ShouldBeNull();
        await Should.NotThrowAsync(() => cache.SetAsync("clave", [1]));
    }

    [Fact]
    public void Registro_sin_redis_no_registra_cache_distribuida()
    {
        var servicios = new ServiceCollection();
        servicios.AgregarCacheDistribuida(new ConfigurationBuilder().Build());

        servicios.ShouldNotContain(d => d.ServiceType == typeof(IDistributedCache));
    }

    [Fact]
    public async Task Tras_un_fallo_no_toca_redis_durante_la_ventana_y_luego_reintenta()
    {
        _interno.GetAsync("clave", Arg.Any<CancellationToken>())
            .ThrowsAsync(new RedisConnectionException(ConnectionFailureType.UnableToConnect, "caido"));

        await _cache.GetAsync("clave");
        await _cache.GetAsync("clave");
        await _cache.SetAsync("clave", [1]);
        _cache.Get("clave");

        await _interno.Received(1).GetAsync("clave", Arg.Any<CancellationToken>());
        await _interno.DidNotReceive().SetAsync(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<DistributedCacheEntryOptions>(), Arg.Any<CancellationToken>());
        _interno.DidNotReceive().Get(Arg.Any<string>());

        _reloj.Advance(CacheDistribuidaTolerante.VENTANA_CORTOCIRCUITO + TimeSpan.FromSeconds(1));
        await _cache.GetAsync("clave");

        await _interno.Received(2).GetAsync("clave", Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Dispose_libera_el_cache_interno()
    {
        var interno = Substitute.For<IDistributedCache, IDisposable>();
        var cache = new CacheDistribuidaTolerante(interno, NullLogger<CacheDistribuidaTolerante>.Instance, _reloj);

        cache.Dispose();

        ((IDisposable)interno).Received(1).Dispose();
    }
}
