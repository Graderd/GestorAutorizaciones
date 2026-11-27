using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;

public sealed class PublicadorEventosSinMensajeria : IPublicadorEventos
{
    public Task PublicarAsync<T>(T evento, CancellationToken cancelacion) where T : class
    {
        return Task.CompletedTask;
    }
}
