using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Polly.Registry;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;

public sealed partial class EscritorAuditoriaMongo(
    ColaAuditoria cola,
    ContextoMongo contexto,
    ResiliencePipelineProvider<string> proveedorPipelines,
    ILogger<EscritorAuditoriaMongo> registro) : BackgroundService
{
    public const string NOMBRE_PIPELINE = "mongo";
    public const int TAMANIO_LOTE = 500;
    public static readonly TimeSpan LimiteApagado = TimeSpan.FromSeconds(5);
    public static readonly TimeSpan VentanaLote = TimeSpan.FromSeconds(2);

    private bool _indicesCreados;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!contexto.Disponible)
        {
            RegistrarSinMongo();
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!await cola.Lector.WaitToReadAsync(stoppingToken))
                {
                    break;
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }

            var lote = await LeerLoteAsync(stoppingToken);
            await EscribirLoteAsync(lote, CancellationToken.None);
        }

        using var limite = new CancellationTokenSource(LimiteApagado);
        await VaciarPendientesAsync(limite.Token);
    }

    private async Task<List<object>> LeerLoteAsync(CancellationToken stoppingToken)
    {
        var lote = new List<object>(TAMANIO_LOTE);
        using var ventana = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        ventana.CancelAfter(VentanaLote);

        while (lote.Count < TAMANIO_LOTE)
        {
            if (cola.Lector.TryRead(out var elemento))
            {
                lote.Add(elemento);
                continue;
            }

            try
            {
                if (!await cola.Lector.WaitToReadAsync(ventana.Token))
                {
                    break;
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        return lote;
    }

    private async Task VaciarPendientesAsync(CancellationToken limite)
    {
        var lote = new List<object>(TAMANIO_LOTE);
        while (!limite.IsCancellationRequested && cola.Lector.TryRead(out var elemento))
        {
            lote.Add(elemento);
            if (lote.Count == TAMANIO_LOTE)
            {
                await EscribirLoteAsync(lote, limite);
                lote = new List<object>(TAMANIO_LOTE);
            }
        }

        await EscribirLoteAsync(lote, limite);
    }

    private async Task EscribirLoteAsync(List<object> lote, CancellationToken cancelacionLote = default)
    {
        if (lote.Count == 0 || !contexto.Disponible)
        {
            return;
        }

        var auditoria = lote.OfType<RegistroAuditoria>().ToList();
        var trafico = lote.OfType<RegistroTraficoHttp>().ToList();
        var pipeline = proveedorPipelines.GetPipeline(NOMBRE_PIPELINE);

        try
        {
            await pipeline.ExecuteAsync(async cancelacion =>
            {
                await AsegurarIndicesAsync(cancelacion);
                if (auditoria.Count > 0)
                {
                    await contexto.RegistrosAuditoria.InsertManyAsync(auditoria, cancellationToken: cancelacion);
                    auditoria.Clear();
                }

                if (trafico.Count > 0)
                {
                    await contexto.TraficoHttp.InsertManyAsync(trafico, cancellationToken: cancelacion);
                    trafico.Clear();
                }
            }, cancelacionLote);
        }
        catch (Exception excepcion)
        {
            RegistrarFalla(excepcion, auditoria.Count, trafico.Count);
        }
    }

    private async Task AsegurarIndicesAsync(CancellationToken cancelacion)
    {
        if (_indicesCreados)
        {
            return;
        }

        await contexto.RegistrosAuditoria.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<RegistroAuditoria>(Builders<RegistroAuditoria>.IndexKeys.Descending(x => x.FechaHora)),
            new CreateIndexModel<RegistroAuditoria>(Builders<RegistroAuditoria>.IndexKeys.Ascending(x => x.IdUsuario))
        ], cancellationToken: cancelacion);
        await contexto.TraficoHttp.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<RegistroTraficoHttp>(Builders<RegistroTraficoHttp>.IndexKeys.Descending(x => x.Timestamp)),
            new CreateIndexModel<RegistroTraficoHttp>(Builders<RegistroTraficoHttp>.IndexKeys.Ascending(x => x.IdUsuario))
        ], cancellationToken: cancelacion);
        _indicesCreados = true;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Mongo no esta configurado; los registros de auditoria se descartan.")]
    private partial void RegistrarSinMongo();

    [LoggerMessage(Level = LogLevel.Error, Message = "No se pudo escribir el lote de auditoria en Mongo; se descartan {Auditoria} registros de auditoria y {Trafico} de trafico.")]
    private partial void RegistrarFalla(Exception excepcion, int auditoria, int trafico);
}
