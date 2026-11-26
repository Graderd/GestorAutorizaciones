using System.Linq.Expressions;
using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Aplicacion.Interfaces.Repositorios;

public class RepositorioFiltroBase<T> where T : EntidadBase<Guid>
{
    public Expression<Func<T, bool>>? Filtro { get; set; }
    public Expression<Func<T, object>>[]? Inclusiones { get; set; }
    public Func<IQueryable<T>, IOrderedQueryable<T>>? Orden { get; set; }
    public int IndicePagina { get; set; }
    public int ElementosPorPagina { get; set; } = 100;
    public bool SinSeguimiento { get; set; } = true;
}
