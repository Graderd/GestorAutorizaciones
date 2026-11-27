using GestorAutorizaciones.Aplicacion.Eventos.ARS;
using GestorAutorizaciones.Infraestructura.Hubs;
using MassTransit;
using Microsoft.AspNetCore.SignalR;

namespace GestorAutorizaciones.Infraestructura.Mensajeria.Consumidores;

public sealed class NotificadorAutorizacionesSignalR(IHubContext<HubAutorizaciones> hub) :
    IConsumer<AutorizacionCreada>,
    IConsumer<AutorizacionActualizada>,
    IConsumer<AutorizacionInactivada>
{
    public Task Consume(ConsumeContext<AutorizacionCreada> context)
    {
        return hub.Clients.All.SendAsync(HubAutorizaciones.AUTORIZACION_CREADA, context.Message, context.CancellationToken);
    }

    public Task Consume(ConsumeContext<AutorizacionActualizada> context)
    {
        return hub.Clients.All.SendAsync(HubAutorizaciones.AUTORIZACION_ACTUALIZADA, context.Message, context.CancellationToken);
    }

    public Task Consume(ConsumeContext<AutorizacionInactivada> context)
    {
        return hub.Clients.All.SendAsync(HubAutorizaciones.AUTORIZACION_INACTIVADA, context.Message, context.CancellationToken);
    }
}
