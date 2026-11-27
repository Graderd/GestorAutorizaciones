using FluentValidation;
using GestorAutorizaciones.Aplicacion.Comportamientos;
using GestorAutorizaciones.Aplicacion.Utilidades;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GestorAutorizaciones.Aplicacion;

public static class ExtensionesAplicacion
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection servicios)
    {
        var ensamblado = typeof(ExtensionesAplicacion).Assembly;

        servicios.AddMediatR(configuracion =>
        {
            configuracion.RegisterServicesFromAssembly(ensamblado);
            configuracion.AddOpenBehavior(typeof(ComportamientoRegistro<,>));
            configuracion.AddOpenBehavior(typeof(ComportamientoValidacion<,>));
            configuracion.AddOpenBehavior(typeof(ComportamientoTransaccional<,>));
        });
        servicios.AddSingleton(ConfiguracionMapeos.Crear());
        servicios.AddScoped<IMapper, ServiceMapper>();
        servicios.AddValidatorsFromAssembly(ensamblado, includeInternalTypes: true);
        servicios.TryAddSingleton(TimeProvider.System);
        servicios.AddScoped<ValidadorReferenciasAutorizacion>();

        return servicios;
    }
}
