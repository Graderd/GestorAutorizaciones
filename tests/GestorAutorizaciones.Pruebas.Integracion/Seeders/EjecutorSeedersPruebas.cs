using System.Diagnostics.CodeAnalysis;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using GestorAutorizaciones.Seeders;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Seeders;

[Collection("Sql")]
public sealed class EjecutorSeedersPruebas(ContenedorSqlFixture fixture) : IDisposable
{
    private readonly string _carpeta = Directory.CreateTempSubdirectory("seeders_").FullName;

    public void Dispose()
    {
        Directory.Delete(_carpeta, true);
    }

    [Fact]
    public async Task Ejecuta_en_orden()
    {
        var cadena = fixture.CrearCadenaConexionBaseNueva();
        Escribir("02_b.sql", "INSERT INTO dbo.TablaPrueba (Valor) VALUES (N'segundo');");
        Escribir("01_a.sql", "CREATE TABLE dbo.TablaPrueba (Valor nvarchar(50) NOT NULL);");

        await Crear(cadena, 1m).EjecutarAsync();

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM dbo.TablaPrueba")).ShouldBe(1);
    }

    [Fact]
    public async Task Ejecuta_en_orden_por_subcarpeta()
    {
        var cadena = fixture.CrearCadenaConexionBaseNueva();
        Escribir("02_Tipos/01_b.sql", "INSERT INTO dbo.TablaPrueba (Valor) VALUES (N'x');");
        Escribir("01_Localidades/01_a.sql", "CREATE TABLE dbo.TablaPrueba (Valor nvarchar(50) NOT NULL);");

        await Crear(cadena, 1m).EjecutarAsync();

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.HistorialSeeders WHERE NombreArchivo IN (N'01_Localidades/01_a.sql', N'02_Tipos/01_b.sql')"))
            .ShouldBe(2);
    }

    [Fact]
    public async Task Segunda_ejecucion_no_repite()
    {
        var cadena = fixture.CrearCadenaConexionBaseNueva();
        Escribir("01_a.sql", "CREATE TABLE dbo.TablaPrueba (Valor nvarchar(50) NOT NULL);");
        Escribir("02_b.sql", "INSERT INTO dbo.TablaPrueba (Valor) VALUES (N'uno');");

        await Crear(cadena, 1m).EjecutarAsync();
        await Crear(cadena, 1m).EjecutarAsync();

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.HistorialSeeders")).ShouldBe(2);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM dbo.TablaPrueba")).ShouldBe(1);
    }

    [Fact]
    public async Task Archivo_con_error_revierte_y_no_registra()
    {
        var cadena = fixture.CrearCadenaConexionBaseNueva();
        Escribir("01_a.sql", "CREATE TABLE dbo.TablaPrueba (Valor nvarchar(50) NOT NULL);");
        Escribir("02_b.sql", "INSERT INTO dbo.TablaPrueba (Valor) VALUES (N'parcial');\nINSERT INTO dbo.NoExiste (Valor) VALUES (N'x');");

        await Should.ThrowAsync<SqlException>(() => Crear(cadena, 1m).EjecutarAsync());

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM dbo.TablaPrueba")).ShouldBe(0);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.HistorialSeeders")).ShouldBe(1);
    }

    [Fact]
    public async Task Reemplaza_marcador_de_escala()
    {
        var cadena = fixture.CrearCadenaConexionBaseNueva();
        Escribir("01_a.sql", "CREATE TABLE dbo.TablaPrueba (Valor decimal(9,4) NOT NULL);");
        Escribir("02_b.sql", "INSERT INTO dbo.TablaPrueba (Valor) VALUES (@@ESCALA@@);");

        await Crear(cadena, 0.25m).EjecutarAsync();

        (await Escalar<decimal>(cadena, "SELECT Valor FROM dbo.TablaPrueba")).ShouldBe(0.25m);
    }

    private EjecutorSeeders Crear(string cadena, decimal escala)
    {
        return new EjecutorSeeders(cadena, _carpeta, escala, NullLogger.Instance);
    }

    private void Escribir(string rutaRelativa, string contenido)
    {
        var ruta = Path.Combine(_carpeta, rutaRelativa);
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        File.WriteAllText(ruta, contenido);
    }

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Consultas literales de prueba")]
    private static async Task<T> Escalar<T>(string cadena, string consulta)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(consulta, conexion);
        return (T)(await comando.ExecuteScalarAsync())!;
    }
}
