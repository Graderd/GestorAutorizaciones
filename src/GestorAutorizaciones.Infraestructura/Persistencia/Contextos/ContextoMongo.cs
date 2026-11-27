using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Contextos;

public class OpcionesMongo
{
    public const string SECCION = "Mongo";
    public string CadenaConexion { get; set; } = string.Empty;
    public string BaseDatos { get; set; } = "Auditoria";
}

public class ContextoMongo
{
    public const string COLECCION_AUDITORIA = "RegistrosAuditoria";
    public const string COLECCION_TRAFICO = "TraficoHttp";

    private readonly IMongoDatabase? _baseDatos;

    public ContextoMongo(IOptions<OpcionesMongo> opciones)
    {
        var valores = opciones.Value;
        if (string.IsNullOrWhiteSpace(valores.CadenaConexion))
        {
            return;
        }

        _baseDatos = new MongoClient(valores.CadenaConexion).GetDatabase(valores.BaseDatos);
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
