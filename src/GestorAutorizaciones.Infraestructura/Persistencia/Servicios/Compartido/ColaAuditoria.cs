using System.Threading.Channels;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using Microsoft.Extensions.Logging;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;

public sealed partial class ColaAuditoria : IColaAuditoria
{
    public const int CAPACIDAD_POR_DEFECTO = 10_000;

    private readonly Channel<object> _canal;
    private readonly ILogger _registro;

    public ColaAuditoria(ILogger<ColaAuditoria> registro, int capacidad = CAPACIDAD_POR_DEFECTO)
    {
        _registro = registro;
        var opciones = new BoundedChannelOptions(capacidad)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        };
        _canal = Channel.CreateBounded<object>(opciones, descartado => RegistrarDescarte(descartado.GetType().Name));
    }

    public ChannelReader<object> Lector => _canal.Reader;

    public bool Encolar(RegistroAuditoria registro)
    {
        return _canal.Writer.TryWrite(registro);
    }

    public bool Encolar(RegistroTraficoHttp registro)
    {
        return _canal.Writer.TryWrite(registro);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "La cola de auditoria esta llena; se descarto el registro mas antiguo de tipo {Tipo}.")]
    private partial void RegistrarDescarte(string tipo);
}
