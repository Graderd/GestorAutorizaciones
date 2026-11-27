using MongoDB.Driver;
using Testcontainers.MongoDb;

namespace GestorAutorizaciones.Pruebas.Integracion.Auditoria;

internal static class ContenedorMongo
{
    public static MongoDbContainer Crear()
    {
        return new MongoDbBuilder("mongo:7.0").Build();
    }

    public static string CadenaConTiempoCorto(string cadena)
    {
        var constructor = new MongoUrlBuilder(cadena)
        {
            ServerSelectionTimeout = TimeSpan.FromMilliseconds(500),
            ConnectTimeout = TimeSpan.FromMilliseconds(500)
        };
        return constructor.ToString();
    }
}
