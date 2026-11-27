using GestorAutorizaciones.Infraestructura.Mensajeria;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace GestorAutorizaciones.Infraestructura.Salud;

public sealed class ConexionRabbitSalud(IOptions<OpcionesRabbitMq> opciones) : IAsyncDisposable
{
    public static readonly TimeSpan TIEMPO_CONEXION = TimeSpan.FromSeconds(3);

    private readonly SemaphoreSlim _candado = new(1, 1);
    private IConnection? _conexion;

    public async Task<IConnection> ObtenerAsync()
    {
        if (!await _candado.WaitAsync(TIEMPO_CONEXION))
        {
            throw new TimeoutException("La conexion de salud a RabbitMQ esta ocupada.");
        }

        try
        {
            if (_conexion is { IsOpen: true })
            {
                return _conexion;
            }

            if (_conexion is not null)
            {
                await LiberarSinFallarAsync(_conexion);
                _conexion = null;
            }

            _conexion = await CrearFabrica(opciones.Value).CreateConnectionAsync();
            return _conexion;
        }
        finally
        {
            _candado.Release();
        }
    }

    public static ConnectionFactory CrearFabrica(OpcionesRabbitMq valores)
    {
        return new ConnectionFactory
        {
            HostName = valores.Host,
            VirtualHost = valores.VirtualHost,
            UserName = valores.Usuario,
            Password = valores.Contrasenia,
            RequestedConnectionTimeout = TIEMPO_CONEXION
        };
    }

    public async ValueTask DisposeAsync()
    {
        if (_conexion is not null)
        {
            await LiberarSinFallarAsync(_conexion);
        }

        _candado.Dispose();
    }

    private static async Task LiberarSinFallarAsync(IConnection conexion)
    {
        try
        {
            await conexion.DisposeAsync();
        }
        catch (Exception excepcion) when (excepcion is not OperationCanceledException)
        {
        }
    }
}
