using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.ARS;

public class CalculadoraDistribucionMontos(IDbContextFactory<ContextoAplicacion> fabricaContextos, HybridCache cache) : ICalculadoraDistribucionMontos
{
    public const string CLAVE_CACHE = "reglas-distribucion";

    private static readonly HybridCacheEntryOptions _opcionesCache = new()
    {
        Expiration = TimeSpan.FromMinutes(10),
        LocalCacheExpiration = TimeSpan.FromMinutes(10)
    };

    public async Task<DistribucionMonto> CalcularAsync(Guid idTipoServicio, decimal montoReclamado, DateTime fechaUtc, CancellationToken cancelacion)
    {
        var reglas = await cache.GetOrCreateAsync(
            CLAVE_CACHE,
            async cancelacionCache =>
            {
                await using var contexto = await fabricaContextos.CreateDbContextAsync(cancelacionCache);
                return await contexto.ReglasDistribucion
                    .AsNoTracking()
                    .Where(r => r.Activo)
                    .ToListAsync(cancelacionCache);
            },
            _opcionesCache,
            cancellationToken: cancelacion);

        var regla = reglas
            .Where(r => r.IdTipoServicio == idTipoServicio || r.IdTipoServicio == null)
            .Where(r => r.EstaVigenteEn(fechaUtc))
            .OrderByDescending(r => r.IdTipoServicio.HasValue)
            .ThenByDescending(r => r.VigenteDesde)
            .FirstOrDefault()
            ?? throw new ExcepcionSistema(MensajesValidacion.SIN_REGLA_DISTRIBUCION);

        return regla.Calcular(montoReclamado);
    }
}
