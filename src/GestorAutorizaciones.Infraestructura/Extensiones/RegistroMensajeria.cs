using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Mensajeria;
using GestorAutorizaciones.Infraestructura.Mensajeria.Consumidores;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroMensajeria
{
    private const int REINTENTOS = 5;
    private static readonly TimeSpan _esperaMinima = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan _esperaMaxima = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan _incrementoEspera = TimeSpan.FromSeconds(2);

    public static IServiceCollection AgregarMensajeria(this IServiceCollection servicios, IConfiguration configuracion)
    {
        var opciones = configuracion.GetSection(OpcionesRabbitMq.SECCION).Get<OpcionesRabbitMq>() ?? new OpcionesRabbitMq();
        servicios.AddSignalR();
        servicios.AddScoped<IPublicadorEventos, PublicadorEventos>();
        servicios.AddMassTransit(registro =>
        {
            ConfigurarRegistro(registro);
            if (string.IsNullOrWhiteSpace(opciones.Host))
            {
                registro.UsingInMemory((contexto, bus) => bus.ConfigureEndpoints(contexto));
                return;
            }

            registro.UsingRabbitMq((contexto, bus) =>
            {
                bus.Host(opciones.Host, opciones.VirtualHost, host =>
                {
                    host.Username(opciones.Usuario);
                    host.Password(opciones.Contrasenia);
                });
                bus.ConfigureEndpoints(contexto);
            });
        });

        return servicios;
    }

    public static void ConfigurarRegistro(IBusRegistrationConfigurator registro)
    {
        registro.AddConsumer<NotificadorAutorizacionesSignalR>();
        registro.AddEntityFrameworkOutbox<ContextoAplicacion>(outbox =>
        {
            outbox.UseSqlServer();
            outbox.UseBusOutbox();
        });
        registro.AddConfigureEndpointsCallback((_, _, endpoint) => ConfigurarReintentos(endpoint));
    }

    private static void ConfigurarReintentos(IReceiveEndpointConfigurator endpoint)
    {
        endpoint.UseMessageRetry(reintento => reintento.Exponential(REINTENTOS, _esperaMinima, _esperaMaxima, _incrementoEspera));
    }
}
