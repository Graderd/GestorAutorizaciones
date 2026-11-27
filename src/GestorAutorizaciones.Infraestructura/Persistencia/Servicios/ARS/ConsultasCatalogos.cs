using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Comun;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.ARS;

public class ConsultasCatalogos(ContextoAplicacion contexto, TypeAdapterConfig configuracion, HybridCache cache) : IConsultasCatalogos
{
    public const string CLAVE_TIPOS_PRESTADORES = "catalogo-tipos-prestadores";
    public const string CLAVE_TIPOS_SERVICIOS = "catalogo-tipos-servicios";

    private static readonly HybridCacheEntryOptions _opcionesCache = new()
    {
        Expiration = TimeSpan.FromHours(1),
        LocalCacheExpiration = TimeSpan.FromHours(1)
    };

    public Task<RespuestaPaginacionBase<AfiliadoDto>> ListarAfiliadosAsync(FiltroCatalogoDto filtro, CancellationToken cancelacion)
    {
        var consulta = contexto.Afiliados.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filtro.Texto))
        {
            var texto = filtro.Texto.Trim();
            consulta = consulta.Where(a => a.NumeroAfiliado == texto
                || a.Persona.NumeroDocumento == texto
                || a.Persona.Nombre.StartsWith(texto)
                || a.Persona.Apellido.StartsWith(texto));
        }

        return PaginarAsync<Afiliado, AfiliadoDto>(consulta.OrderBy(a => a.NumeroAfiliado), filtro, cancelacion);
    }

    public Task<RespuestaPaginacionBase<PrestadorDto>> ListarPrestadoresAsync(FiltroCatalogoDto filtro, CancellationToken cancelacion)
    {
        var consulta = contexto.Prestadores.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filtro.Texto))
        {
            var texto = filtro.Texto.Trim();
            consulta = consulta.Where(p => p.NumeroPrestador == texto
                || (p.Contacto.Persona != null && (p.Contacto.Persona.Nombre.StartsWith(texto) || p.Contacto.Persona.Apellido.StartsWith(texto)))
                || (p.Contacto.Empresa != null && p.Contacto.Empresa.Nombre.StartsWith(texto)));
        }

        return PaginarAsync<Prestador, PrestadorDto>(consulta.OrderBy(p => p.NumeroPrestador), filtro, cancelacion);
    }

    public Task<RespuestaPaginacionBase<IntermediarioDto>> ListarIntermediariosAsync(FiltroCatalogoDto filtro, CancellationToken cancelacion)
    {
        var consulta = contexto.Intermediarios.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filtro.Texto))
        {
            var texto = filtro.Texto.Trim();
            consulta = consulta.Where(i => i.NumeroIntermediario == texto
                || (i.Contacto.Persona != null && (i.Contacto.Persona.Nombre.StartsWith(texto) || i.Contacto.Persona.Apellido.StartsWith(texto)))
                || (i.Contacto.Empresa != null && i.Contacto.Empresa.Nombre.StartsWith(texto)));
        }

        return PaginarAsync<Intermediario, IntermediarioDto>(consulta.OrderBy(i => i.NumeroIntermediario), filtro, cancelacion);
    }

    public Task<RespuestaPaginacionBase<ContratanteDto>> ListarContratantesAsync(FiltroCatalogoDto filtro, CancellationToken cancelacion)
    {
        var consulta = contexto.Contratantes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filtro.Texto))
        {
            var texto = filtro.Texto.Trim();
            consulta = consulta.Where(c => c.NumeroContratante == texto
                || (c.Contacto.Persona != null && (c.Contacto.Persona.Nombre.StartsWith(texto) || c.Contacto.Persona.Apellido.StartsWith(texto)))
                || (c.Contacto.Empresa != null && c.Contacto.Empresa.Nombre.StartsWith(texto)));
        }

        return PaginarAsync<Contratante, ContratanteDto>(consulta.OrderBy(c => c.NumeroContratante), filtro, cancelacion);
    }

    public Task<RespuestaPaginacionBase<ServicioDto>> ListarServiciosAsync(FiltroCatalogoDto filtro, Guid? idTipoServicio, CancellationToken cancelacion)
    {
        var consulta = contexto.Servicios.AsNoTracking();
        if (idTipoServicio is not null)
        {
            consulta = consulta.Where(s => s.IdTipoServicio == idTipoServicio);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Texto))
        {
            var texto = filtro.Texto.Trim();
            consulta = consulta.Where(s => s.Codigo == texto || s.Descripcion.StartsWith(texto));
        }

        return PaginarAsync<Servicio, ServicioDto>(consulta.OrderBy(s => s.Codigo), filtro, cancelacion);
    }

    public Task<List<CatalogoDto>> ListarTiposPrestadoresAsync(CancellationToken cancelacion)
    {
        return ListarCatalogoAsync(CLAVE_TIPOS_PRESTADORES, contexto.TiposPrestadores, cancelacion);
    }

    public Task<List<CatalogoDto>> ListarTiposServiciosAsync(CancellationToken cancelacion)
    {
        return ListarCatalogoAsync(CLAVE_TIPOS_SERVICIOS, contexto.TiposServicios, cancelacion);
    }

    private async Task<List<CatalogoDto>> ListarCatalogoAsync<TEntidad>(string clave, IQueryable<TEntidad> origen, CancellationToken cancelacion)
        where TEntidad : EntidadCatalogo
    {
        return await cache.GetOrCreateAsync(
            clave,
            async cancelacionCache => await origen
                .AsNoTracking()
                .Where(t => t.Activo)
                .OrderBy(t => t.Codigo)
                .ProjectToType<CatalogoDto>(configuracion)
                .ToListAsync(cancelacionCache),
            _opcionesCache,
            cancellationToken: cancelacion);
    }

    private async Task<RespuestaPaginacionBase<TDto>> PaginarAsync<TEntidad, TDto>(IOrderedQueryable<TEntidad> consulta, FiltroCatalogoDto filtro, CancellationToken cancelacion)
    {
        var filas = await consulta
            .Skip(checked((filtro.IndicePagina - 1) * filtro.TamanioPagina))
            .Take(filtro.TamanioPagina + 1)
            .ProjectToType<TDto>(configuracion)
            .ToListAsync(cancelacion);

        var tieneMas = filas.Count > filtro.TamanioPagina;
        if (tieneMas)
        {
            filas.RemoveAt(filas.Count - 1);
        }

        return new RespuestaPaginacionBase<TDto>(filas, filtro.TamanioPagina, null, tieneMas, filtro.IndicePagina, null);
    }
}
