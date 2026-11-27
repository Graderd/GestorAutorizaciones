using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.UnidadDeTrabajo;
using GestorAutorizaciones.Infraestructura.Persistencia.Repositorios;
using GestorAutorizaciones.Infraestructura.Persistencia.Repositorios.ARS;
using Microsoft.Extensions.DependencyInjection;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroRepositorios
{
    public static IServiceCollection AgregarRepositorios(this IServiceCollection servicios)
    {
        servicios.AddScoped(typeof(IRepositorioBase<>), typeof(RepositorioBase<>));
        servicios.AddScoped<IRepositorioAutorizaciones, RepositorioAutorizaciones>();
        servicios.AddScoped<IUnidadDeTrabajo, Persistencia.UnidadDeTrabajo.UnidadDeTrabajo>();

        return servicios;
    }
}
