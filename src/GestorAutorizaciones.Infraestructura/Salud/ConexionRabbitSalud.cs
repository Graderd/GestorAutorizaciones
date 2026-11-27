using GestorAutorizaciones.Infraestructura.Mensajeria;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace GestorAutorizaciones.Infraestructura.Salud;

public sealed class ConexionRabbitSalud(IOptions<OpcionesRabbitMq> opciones) : IAsyncDisposable
{
    private readonly SemaphoreSlim _candado = new(1, 1);
    private IConnection? _conexion;

    public async Task<IConnection> ObtenerAsync()
    {
        await _candado.WaitAsync();
        try
        {
            if (_conexion is { IsOpen: true })
            {
                return _conexion;
            }

            if (_conexion is not null)
            {
                await _conexion.DisposeAsync();
            }

            var valores = opciones.Value;
            var fabrica = new ConnectionFactory
            {
                HostName = valores.Host,
                VirtualHost = valores.VirtualHost,
                UserName = valores.Usuario,
                Password = valores.Contrasenia
            };
            _conexion = await fabrica.CreateConnectionAsync();
            return _conexion;
        }
        finally
        {
            _candado.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_conexion is not null)
        {
            await _conexion.DisposeAsync();
        }

        _candado.Dispose();
    }
}
