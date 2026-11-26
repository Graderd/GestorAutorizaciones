using System.Linq.Expressions;
using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Aplicacion.Interfaces.Repositorios;

public interface IRepositorioBase<T> where T : EntidadBase<Guid>
{
    IQueryable<T> Entidades { get; }
    Task<IEnumerable<T>> ObtenerListado(RepositorioFiltroBase<T> filtroBase);
    Task<T?> ObtenerPorIdAsync(Guid id, RepositorioFiltroBase<T>? filtroBase = null);
    Task<T?> ObtenerPorFiltroAsync(RepositorioFiltroBase<T> filtroBase);
    Task<T> AgregarAsync(T entidad);
    Task<IEnumerable<T>> AgregarMuchosAsync(T[] entidades);
    T Actualizar(T entidadAntigua, T entidadNueva);
    void Eliminar(Guid id);
    void Eliminar(T entidad);
    void EliminarMuchos(T[] entidades);
    Task<bool> ExisteAsync(Expression<Func<T, bool>> filtro, CancellationToken cancelacion);
}
