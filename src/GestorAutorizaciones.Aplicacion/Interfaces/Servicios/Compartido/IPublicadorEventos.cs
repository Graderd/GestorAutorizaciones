namespace GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;

public interface IPublicadorEventos
{
    Task PublicarAsync<T>(T evento, CancellationToken cancelacion) where T : class;
}
