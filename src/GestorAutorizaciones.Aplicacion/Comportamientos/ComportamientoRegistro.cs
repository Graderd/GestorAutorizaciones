using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace GestorAutorizaciones.Aplicacion.Comportamientos;

public partial class ComportamientoRegistro<TSolicitud, TRespuesta>(ILogger<ComportamientoRegistro<TSolicitud, TRespuesta>> registrador)
    : IPipelineBehavior<TSolicitud, TRespuesta> where TSolicitud : notnull
{
    public async Task<TRespuesta> Handle(TSolicitud request, RequestHandlerDelegate<TRespuesta> next, CancellationToken cancellationToken)
    {
        var nombre = typeof(TSolicitud).Name;
        var inicio = Stopwatch.GetTimestamp();
        RegistrarInicio(nombre);
        try
        {
            var respuesta = await next(cancellationToken);
            var duracion = Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
            RegistrarFin(nombre, duracion);
            return respuesta;
        }
        catch (Exception excepcion)
        {
            var duracion = Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
            RegistrarFalla(excepcion, nombre, duracion);
            throw;
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Procesando {Solicitud}")]
    private partial void RegistrarInicio(string solicitud);

    [LoggerMessage(Level = LogLevel.Information, Message = "Procesada {Solicitud} en {DuracionMs} ms")]
    private partial void RegistrarFin(string solicitud, double duracionMs);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Fallo {Solicitud} tras {DuracionMs} ms")]
    private partial void RegistrarFalla(Exception excepcion, string solicitud, double duracionMs);
}
