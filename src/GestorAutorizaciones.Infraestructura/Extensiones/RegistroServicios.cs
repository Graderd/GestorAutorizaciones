using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.ARS;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using Microsoft.Extensions.DependencyInjection;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroServicios
{
    public static IServiceCollection AgregarServicios<TServicioAutenticacion>(this IServiceCollection servicios)
        where TServicioAutenticacion : class, IServicioAutenticacion
    {
        servicios.AddHttpContextAccessor();
        servicios.AddScoped<IServicioAutenticacion, TServicioAutenticacion>();
        servicios.AddScoped<ICalculadoraDistribucionMontos, CalculadoraDistribucionMontos>();
        servicios.AddScoped<IConsultasAutorizaciones, ConsultasAutorizaciones>();
        servicios.AddScoped<IConsultasCatalogos, ConsultasCatalogos>();
        servicios.AddSingleton<IServicioCifrado, ServicioCifrado>();
        servicios.AddScoped<IPublicadorEventos, PublicadorEventosSinMensajeria>();

        return servicios;
    }
}
