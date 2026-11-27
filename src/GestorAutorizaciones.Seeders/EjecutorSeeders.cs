using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GestorAutorizaciones.Seeders;

public sealed partial class EjecutorSeeders(
    string cadenaConexion,
    string carpetaSeeders,
    decimal escala,
    ILogger logger,
    bool recuperacionSimple = false)
{
    private const string MARCADOR_ESCALA = "@@ESCALA@@";
    private const string USUARIO_SISTEMA = "Sistema";
    private const int INTENTOS_MIGRACION = 5;
    private const int ESPERA_BASE_SEGUNDOS = 3;
    private static readonly HashSet<int> ERRORES_ARRANQUE = [1801, 4060, 4063, 18456, 18451, 233, 53, 40, -1, -2, 10053, 10054, 10060, 10061];

    public async Task EjecutarAsync(CancellationToken cancelacion = default)
    {
        await MigrarConReintentosAsync(cancelacion);
        if (recuperacionSimple)
        {
            await EstablecerRecuperacionSimpleAsync(cancelacion);
        }

        var archivos = ListarArchivos();
        await using var conexion = new SqlConnection(cadenaConexion);
        await conexion.OpenAsync(cancelacion);
        var ejecutados = await LeerHistorialAsync(conexion, cancelacion);

        foreach (var (nombre, ruta) in archivos)
        {
            if (ejecutados.Contains(nombre))
            {
                RegistroSeeders.SeederOmitido(logger, nombre);
                continue;
            }

            await EjecutarArchivoAsync(conexion, nombre, ruta, cancelacion);
        }
    }

    private async Task MigrarConReintentosAsync(CancellationToken cancelacion)
    {
        for (var intento = 1; ; intento++)
        {
            try
            {
                await MigrarAsync(cancelacion);
                return;
            }
            catch (SqlException excepcion) when (intento < INTENTOS_MIGRACION && ERRORES_ARRANQUE.Contains(excepcion.Number))
            {
                await Task.Delay(TimeSpan.FromSeconds(ESPERA_BASE_SEGUNDOS * intento), cancelacion);
            }
        }
    }

    private async Task MigrarAsync(CancellationToken cancelacion)
    {
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>()
            .UseSqlServer(cadenaConexion)
            .Options;
        await using var contexto = new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System);
        await contexto.Database.MigrateAsync(cancelacion);
    }

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Sentencia constante sin entrada externa")]
    private async Task EstablecerRecuperacionSimpleAsync(CancellationToken cancelacion)
    {
        await using var conexion = new SqlConnection(cadenaConexion);
        await conexion.OpenAsync(cancelacion);
        await using var comando = new SqlCommand("ALTER DATABASE CURRENT SET RECOVERY SIMPLE", conexion) { CommandTimeout = 0 };
        await comando.ExecuteNonQueryAsync(cancelacion);
    }

    private List<(string Nombre, string Ruta)> ListarArchivos()
    {
        if (!Directory.Exists(carpetaSeeders))
        {
            return [];
        }

        return Directory.EnumerateFiles(carpetaSeeders, "*.sql", SearchOption.AllDirectories)
            .Select(ruta => (Nombre: Path.GetRelativePath(carpetaSeeders, ruta).Replace('\\', '/'), Ruta: ruta))
            .OrderBy(archivo => archivo.Nombre, StringComparer.Ordinal)
            .ToList();
    }

    private static async Task<HashSet<string>> LeerHistorialAsync(SqlConnection conexion, CancellationToken cancelacion)
    {
        var nombres = new HashSet<string>(StringComparer.Ordinal);
        await using var comando = new SqlCommand("SELECT NombreArchivo FROM Seguridad.HistorialSeeders", conexion);
        await using var lector = await comando.ExecuteReaderAsync(cancelacion);
        while (await lector.ReadAsync(cancelacion))
        {
            nombres.Add(lector.GetString(0));
        }

        return nombres;
    }

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Los scripts provienen de archivos del propio repositorio")]
    private async Task EjecutarArchivoAsync(SqlConnection conexion, string nombre, string ruta, CancellationToken cancelacion)
    {
        RegistroSeeders.SeederEjecutando(logger, nombre);
        var contenido = await File.ReadAllTextAsync(ruta, cancelacion);
        contenido = contenido.Replace(MARCADOR_ESCALA, escala.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);

        await using var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync(cancelacion);
        try
        {
            foreach (var lote in SeparadorLotes().Split(contenido).Where(l => !string.IsNullOrWhiteSpace(l)))
            {
                await using var comando = new SqlCommand(lote, conexion, transaccion) { CommandTimeout = 0 };
                await comando.ExecuteNonQueryAsync(cancelacion);
            }

            await using var registro = new SqlCommand(
                "INSERT INTO Seguridad.HistorialSeeders (NombreArchivo, FechaEjecucion, CreadoPor) VALUES (@nombre, SYSUTCDATETIME(), @usuario)",
                conexion,
                transaccion);
            registro.Parameters.AddWithValue("@nombre", nombre);
            registro.Parameters.AddWithValue("@usuario", USUARIO_SISTEMA);
            await registro.ExecuteNonQueryAsync(cancelacion);

            await transaccion.CommitAsync(cancelacion);
        }
        catch
        {
            await transaccion.RollbackAsync(CancellationToken.None);
            RegistroSeeders.SeederFallido(logger, nombre);
            throw;
        }
    }

    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex SeparadorLotes();
}
