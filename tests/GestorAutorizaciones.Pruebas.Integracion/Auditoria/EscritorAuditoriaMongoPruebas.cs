using System.Globalization;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Dominio.Enumerables;
using GestorAutorizaciones.Infraestructura.Extensiones;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Auditoria;

public class EscritorAuditoriaMongoPruebas
{
    [Fact]
    public async Task Escritor_persiste_lote_en_mongo()
    {
        await using var contenedor = ContenedorMongo.Crear();
        await contenedor.StartAsync();
        var cadena = contenedor.GetConnectionString();
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Mongo:CadenaConexion"] = cadena })
            .Build();
        var servicios = new ServiceCollection();
        servicios.AddLogging();
        servicios.AgregarAuditoriaMongo(configuracion);
        await using var proveedor = servicios.BuildServiceProvider();
        var escritores = proveedor.GetServices<IHostedService>().ToList();
        foreach (var escritor in escritores)
        {
            await escritor.StartAsync(CancellationToken.None);
        }

        var cola = proveedor.GetRequiredService<IColaAuditoria>();
        for (var i = 0; i < 3; i++)
        {
            cola.Encolar(new RegistroAuditoria
            {
                IdUsuario = "u-1",
                Tipo = TipoAuditoria.Crear,
                NombreTabla = "Autorizaciones",
                FechaHora = DateTime.UtcNow,
                ValoresNuevos = "{}",
                PrimaryKey = i.ToString(CultureInfo.InvariantCulture)
            });
        }

        cola.Encolar(new RegistroTraficoHttp { Metodo = "GET", Ruta = "/api/v1/x", CodigoHttp = 200, Timestamp = DateTime.UtcNow });

        var baseDatos = new MongoClient(cadena).GetDatabase("Auditoria");
        var auditoria = baseDatos.GetCollection<RegistroAuditoria>(ContextoMongo.COLECCION_AUDITORIA);
        var trafico = baseDatos.GetCollection<RegistroTraficoHttp>(ContextoMongo.COLECCION_TRAFICO);
        await EsperarAsync(async () =>
            await auditoria.CountDocumentsAsync(FilterDefinition<RegistroAuditoria>.Empty) == 3
            && await trafico.CountDocumentsAsync(FilterDefinition<RegistroTraficoHttp>.Empty) == 1);

        var guardados = await auditoria.Find(FilterDefinition<RegistroAuditoria>.Empty).ToListAsync();
        guardados.ShouldAllBe(r => r.IdUsuario == "u-1" && r.Tipo == TipoAuditoria.Crear && r.NombreTabla == "Autorizaciones");
        guardados.Select(r => r.PrimaryKey).Order().ToList().ShouldBe(["0", "1", "2"]);
        var indices = await (await auditoria.Indexes.ListAsync()).ToListAsync();
        indices.Count.ShouldBeGreaterThanOrEqualTo(3);

        foreach (var escritor in escritores)
        {
            await escritor.StopAsync(CancellationToken.None);
        }
    }

    private static async Task EsperarAsync(Func<Task<bool>> condicion)
    {
        var limite = DateTime.UtcNow.AddSeconds(30);
        while (DateTime.UtcNow < limite)
        {
            if (await condicion())
            {
                return;
            }

            await Task.Delay(200);
        }

        (await condicion()).ShouldBeTrue("Los documentos no llegaron a Mongo a tiempo.");
    }
}
