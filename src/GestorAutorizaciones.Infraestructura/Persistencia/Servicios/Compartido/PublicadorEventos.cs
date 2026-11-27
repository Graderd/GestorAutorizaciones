using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using MassTransit;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;

public sealed class PublicadorEventos(IPublishEndpoint puntoPublicacion) : IPublicadorEventos
{
    public Task PublicarAsync<T>(T evento, CancellationToken cancelacion) where T : class
    {
        return puntoPublicacion.Publish(evento, cancelacion);
    }
}
