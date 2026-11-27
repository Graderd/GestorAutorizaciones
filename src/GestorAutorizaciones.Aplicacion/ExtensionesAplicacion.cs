using FluentValidation;
using GestorAutorizaciones.Aplicacion.Comportamientos;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;
using GestorAutorizaciones.Aplicacion.Utilidades;
using GestorAutorizaciones.Aplicacion.Validadores.ARS.Catalogos;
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
        foreach (var consulta in ensamblado.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IConFiltroCatalogo).IsAssignableFrom(t)))
        {
            servicios.AddScoped(
                typeof(IValidator<>).MakeGenericType(consulta),
                typeof(FiltroCatalogoValidador<>).MakeGenericType(consulta));
        }

        servicios.TryAddSingleton(TimeProvider.System);
        servicios.AddScoped<ValidadorReferenciasAutorizacion>();

        return servicios;
    }
}
