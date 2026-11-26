using System.Linq.Expressions;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios;
using GestorAutorizaciones.Dominio.Entidades.Comun;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using Microsoft.EntityFrameworkCore;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Repositorios;

public class RepositorioBase<T> : IRepositorioBase<T> where T : EntidadBase<Guid>
{
    protected ContextoAplicacion Contexto { get; }

    public RepositorioBase(ContextoAplicacion contexto)
    {
        Contexto = contexto;
        Entidades = contexto.Set<T>();
    }

    public IQueryable<T> Entidades { get; }

    public async Task<IEnumerable<T>> ObtenerListado(RepositorioFiltroBase<T> filtroBase)
    {
        var consulta = Construir(filtroBase);
        if (filtroBase.IndicePagina > 0)
        {
            if (filtroBase.Orden is null)
            {
                consulta = consulta.OrderBy(x => x.Id);
            }

            consulta = consulta
                .Skip((filtroBase.IndicePagina - 1) * filtroBase.ElementosPorPagina)
                .Take(filtroBase.ElementosPorPagina);
        }

        return await consulta.ToListAsync();
    }

    public async Task<T?> ObtenerPorIdAsync(Guid id, RepositorioFiltroBase<T>? filtroBase = null)
    {
        return await Construir(filtroBase ?? new RepositorioFiltroBase<T>()).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<T?> ObtenerPorFiltroAsync(RepositorioFiltroBase<T> filtroBase)
    {
        return await Construir(filtroBase).FirstOrDefaultAsync();
    }

    public async Task<T> AgregarAsync(T entidad)
    {
        await Contexto.Set<T>().AddAsync(entidad);
        return entidad;
    }

    public async Task<IEnumerable<T>> AgregarMuchosAsync(T[] entidades)
    {
        await Contexto.Set<T>().AddRangeAsync(entidades);
        return entidades;
    }

    public T Actualizar(T entidadAntigua, T entidadNueva)
    {
        entidadNueva.Id = entidadAntigua.Id;
        entidadNueva.CreadoPor = entidadAntigua.CreadoPor;
        entidadNueva.FechaCreacion = entidadAntigua.FechaCreacion;
        var entrada = Contexto.Entry(entidadAntigua);
        if (entrada.State == EntityState.Detached)
        {
            Contexto.Set<T>().Attach(entidadAntigua);
        }

        entrada.CurrentValues.SetValues(entidadNueva);
        return entidadAntigua;
    }

    public void Eliminar(Guid id)
    {
        var entidad = Contexto.Set<T>().Local.FirstOrDefault(x => x.Id == id) ?? Activator.CreateInstance<T>();
        entidad.Id = id;
        Contexto.Set<T>().Remove(entidad);
    }

    public void Eliminar(T entidad)
    {
        Contexto.Set<T>().Remove(entidad);
    }

    public void EliminarMuchos(T[] entidades)
    {
        Contexto.Set<T>().RemoveRange(entidades);
    }

    public Task<bool> ExisteAsync(Expression<Func<T, bool>> filtro, CancellationToken cancelacion)
    {
        return Contexto.Set<T>().AnyAsync(filtro, cancelacion);
    }

    private IQueryable<T> Construir(RepositorioFiltroBase<T> filtroBase)
    {
        IQueryable<T> consulta = Contexto.Set<T>();
        if (filtroBase.SinSeguimiento)
        {
            consulta = consulta.AsNoTracking();
        }

        if (filtroBase.Inclusiones is not null)
        {
            foreach (var inclusion in filtroBase.Inclusiones)
            {
                consulta = consulta.Include(inclusion);
            }
        }

        if (filtroBase.Filtro is not null)
        {
            consulta = consulta.Where(filtroBase.Filtro);
        }

        return filtroBase.Orden is null ? consulta : filtroBase.Orden(consulta);
    }
}
