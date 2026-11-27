using System.Diagnostics.CodeAnalysis;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Utilidades;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.ARS;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using GestorAutorizaciones.Seeders;
using MapsterMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.ARS;

[Collection("Sql")]
public sealed class ConsultasAutorizacionesDesempatePruebas(ContenedorSqlFixture fixture) : IDisposable
{
    private const decimal ESCALA = 0.001m;
    private static readonly string _carpetaSeeders = Path.Combine(AppContext.BaseDirectory, "Seeders");
    private static readonly SemaphoreSlim _candado = new(1, 1);
    private static string? _cadenaCompartida;
    private readonly List<ContextoAplicacion> _contextos = [];

    public void Dispose()
    {
        foreach (var contexto in _contextos)
        {
            contexto.Dispose();
        }
    }

    [Theory]
    [InlineData(7)]
    [InlineData(5)]
    [InlineData(13)]
    public async Task Recorrido_con_empates_de_fecha_sigue_el_orden_de_la_base(int tamanioPagina)
    {
        var cadena = await ObtenerBaseConEmpatesAsync();
        var esperados = await ListarIdsAsync(cadena, "SELECT Id FROM ARS.Autorizaciones ORDER BY FechaAutorizacion DESC, Id DESC");
        var consultas = CrearConsultas(cadena);
        var vistos = new List<Guid>();
        var cursoresEnEmpate = 0;
        string? cursor = null;

        do
        {
            var pagina = await consultas.ListarAsync(new FiltroAutorizacionesDto(Cursor: cursor, TamanioPagina: tamanioPagina), CancellationToken.None);
            vistos.AddRange(pagina.Elementos.Select(e => e.Id));
            cursor = pagina.CursorSiguiente;
            if (cursor is not null && pagina.Elementos.Count > 0 && CursorCaeEnEmpate(pagina))
            {
                cursoresEnEmpate++;
            }
        }
        while (cursor is not null);

        cursoresEnEmpate.ShouldBeGreaterThan(0);
        vistos.Count.ShouldBe(esperados.Count);
        vistos.ShouldBe(esperados);
    }

    private static bool CursorCaeEnEmpate(GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers.RespuestaPaginacionBase<AutorizacionListadoDto> pagina)
    {
        CodificadorCursor.IntentarDecodificar(pagina.CursorSiguiente!, out var fecha, out _).ShouldBeTrue();
        return pagina.Elementos.Count(e => e.FechaAutorizacion == fecha) > 1;
    }

    private ConsultasAutorizaciones CrearConsultas(string cadena)
    {
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>().UseSqlServer(cadena).Options;
        var contexto = new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System);
        _contextos.Add(contexto);
        return new ConsultasAutorizaciones(contexto, new Mapper(ConfiguracionMapeos.Crear()));
    }

    private async Task<string> ObtenerBaseConEmpatesAsync()
    {
        await _candado.WaitAsync();
        try
        {
            if (_cadenaCompartida is null)
            {
                Directory.Exists(_carpetaSeeders).ShouldBeTrue();
                var cadena = fixture.CrearCadenaConexionBaseNueva();
                await new EjecutorSeeders(cadena, _carpetaSeeders, ESCALA, NullLogger.Instance).EjecutarAsync();
                await ForzarEmpatesAsync(cadena);
                _cadenaCompartida = cadena;
            }

            return _cadenaCompartida;
        }
        finally
        {
            _candado.Release();
        }
    }

    private static async Task ForzarEmpatesAsync(string cadena)
    {
        const string SQL = """
            WITH Numeradas AS (
                SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) AS Fila FROM ARS.Autorizaciones
            )
            UPDATE a
            SET FechaAutorizacion = CASE (n.Fila % 4)
                WHEN 0 THEN CAST('2030-01-01T10:00:00.0000000' AS datetime2(7))
                WHEN 1 THEN CAST('2030-01-01T10:00:00.1234567' AS datetime2(7))
                WHEN 2 THEN CAST('2030-01-01T10:00:00.1234568' AS datetime2(7))
                ELSE CAST('2030-01-01T10:00:01.0000000' AS datetime2(7)) END
            FROM ARS.Autorizaciones a
            JOIN Numeradas n ON n.Id = a.Id
            WHERE n.Fila <= 120
            """;
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(SQL, conexion);
        (await comando.ExecuteNonQueryAsync()).ShouldBe(120);
    }

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Consultas literales de prueba")]
    private static async Task<List<Guid>> ListarIdsAsync(string cadena, string consulta)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(consulta, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        var ids = new List<Guid>();
        while (await lector.ReadAsync())
        {
            ids.Add(lector.GetGuid(0));
        }

        return ids;
    }
}
