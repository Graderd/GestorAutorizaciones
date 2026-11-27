using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Driver.Core.Extensions.DiagnosticSources;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Contextos;

public class OpcionesMongo
{
    public const string SECCION = "Mongo";
    public string CadenaConexion { get; set; } = string.Empty;
    public string BaseDatos { get; set; } = "Auditoria";
}

public class ContextoMongo : IDisposable
{
    public const string COLECCION_AUDITORIA = "RegistrosAuditoria";
    public const string COLECCION_TRAFICO = "TraficoHttp";

    private readonly IMongoDatabase? _baseDatos;
    private readonly MongoClient? _cliente;

    public ContextoMongo(IOptions<OpcionesMongo> opciones)
    {
        var valores = opciones.Value;
        if (string.IsNullOrWhiteSpace(valores.CadenaConexion))
        {
            return;
        }

        var configuracion = MongoClientSettings.FromConnectionString(valores.CadenaConexion);
        configuracion.ClusterConfigurator = constructor => constructor.Subscribe(new DiagnosticsActivityEventSubscriber());
        _cliente = new MongoClient(configuracion);
        _baseDatos = _cliente.GetDatabase(valores.BaseDatos);
    }

    public IMongoClient Cliente => _cliente ?? throw new InvalidOperationException("Mongo no esta configurado.");

    public void Dispose()
    {
        _cliente?.Dispose();
        GC.SuppressFinalize(this);
    }

    public bool Disponible => _baseDatos is not null;

    public IMongoCollection<RegistroAuditoria> RegistrosAuditoria =>
        Base().GetCollection<RegistroAuditoria>(COLECCION_AUDITORIA);

    public IMongoCollection<RegistroTraficoHttp> TraficoHttp =>
        Base().GetCollection<RegistroTraficoHttp>(COLECCION_TRAFICO);

    private IMongoDatabase Base()
    {
        return _baseDatos ?? throw new InvalidOperationException("Mongo no esta configurado.");
    }
}
