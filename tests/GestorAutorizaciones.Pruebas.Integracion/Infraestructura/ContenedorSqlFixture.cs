using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;

namespace GestorAutorizaciones.Pruebas.Integracion.Infraestructura;

public class ContenedorSqlFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _contenedor = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public string CadenaConexion => _contenedor.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _contenedor.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _contenedor.DisposeAsync();
    }

    public string CrearCadenaConexionBaseNueva()
    {
        var constructor = new SqlConnectionStringBuilder(CadenaConexion)
        {
            InitialCatalog = $"pruebas_{Guid.NewGuid():N}"
        };
        return constructor.ConnectionString;
    }

    public async Task<ContextoAplicacion> CrearContextoMigradoAsync(
        IServicioAutenticacion? servicioAutenticacion = null,
        TimeProvider? proveedorTiempo = null,
        IColaAuditoria? colaAuditoria = null)
    {
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>()
            .UseSqlServer(CrearCadenaConexionBaseNueva())
            .Options;
        var contexto = new ContextoAplicacion(
            opciones,
            servicioAutenticacion ?? new ServicioAutenticacionSistema(),
            proveedorTiempo ?? TimeProvider.System,
            colaAuditoria);
        await contexto.Database.MigrateAsync();
        return contexto;
    }
}

[CollectionDefinition("Sql")]
public class ColeccionSql : ICollectionFixture<ContenedorSqlFixture>;
