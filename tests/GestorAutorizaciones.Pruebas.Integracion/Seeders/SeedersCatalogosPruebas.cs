using System.Diagnostics.CodeAnalysis;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using GestorAutorizaciones.Seeders;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Seeders;

[Collection("Sql")]
public sealed class SeedersCatalogosPruebas(ContenedorSqlFixture fixture)
{
    private static readonly string _carpetaSeeders = Path.Combine(AppContext.BaseDirectory, "Seeders");

    [Fact]
    public async Task Carga_localidades()
    {
        var cadena = await Ejecutar();

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Localidades.Paises WHERE Codigo = N'157'")).ShouldBe(1);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Localidades.Provincias")).ShouldBeGreaterThan(0);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Localidades.Barrios AS b INNER JOIN Localidades.Secciones AS s ON s.Id = b.IdSeccion")).ShouldBeGreaterThan(0);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Localidades.SubBarrios")).ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task Carga_tipos_y_compatibilidad()
    {
        var cadena = await Ejecutar();

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.TiposPrestadoresTiposServicios c INNER JOIN ARS.TiposPrestadores p ON p.Id = c.IdTipoPrestador WHERE p.Codigo = N'CLINICA'")).ShouldBe(6);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.TiposPrestadoresTiposServicios c INNER JOIN ARS.TiposPrestadores p ON p.Id = c.IdTipoPrestador WHERE p.Codigo = N'LABORATORIO'")).ShouldBe(2);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.TiposPrestadoresTiposServicios c INNER JOIN ARS.TiposPrestadores p ON p.Id = c.IdTipoPrestador INNER JOIN ARS.TiposServicios s ON s.Id = c.IdTipoServicio WHERE (p.Codigo = N'MEDICO' AND s.Codigo = N'CONSULTA') OR (p.Codigo = N'FARMACIA' AND s.Codigo = N'MEDICAMENTO')")).ShouldBe(2);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.TiposServicios")).ShouldBe(6);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Relaciones.TipoTelefonos")).ShouldBe(3);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Relaciones.TipoDirecciones")).ShouldBe(3);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.TipoAfiliados")).ShouldBe(2);
    }

    [Fact]
    public async Task Carga_regla_70()
    {
        var cadena = await Ejecutar();

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.ReglasDistribucion WHERE PorcentajeArs = 70.00 AND IdTipoServicio IS NULL AND VigenteDesde = '2000-01-01' AND VigenteHasta IS NULL")).ShouldBe(1);
    }

    [Fact]
    public async Task Carga_servicios_por_tipo()
    {
        var cadena = await Ejecutar();

        (await ContarServicios(cadena, "CONSULTA")).ShouldBeGreaterThanOrEqualTo(30);
        (await ContarServicios(cadena, "EMERGENCIA")).ShouldBe(1);
        (await ContarServicios(cadena, "HOSPITALIZACION")).ShouldBeGreaterThanOrEqualTo(8);
        (await ContarServicios(cadena, "ANALISIS")).ShouldBeGreaterThanOrEqualTo(25);
        (await ContarServicios(cadena, "IMAGENES")).ShouldBeGreaterThanOrEqualTo(10);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.Servicios WHERE Codigo IN (N'PEDIATRIA', N'UROANALISIS', N'EMERGENCIA_GENERAL')")).ShouldBe(3);
    }

    [Fact]
    public async Task Carga_medicamentos()
    {
        var cadena = await Ejecutar();

        (await ContarServicios(cadena, "MEDICAMENTO")).ShouldBeGreaterThanOrEqualTo(15000);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.Servicios WHERE Codigo = N'MED-000001'")).ShouldBe(1);
    }

    [Fact]
    public async Task Reejecutar_scripts_no_duplica()
    {
        var cadena = await Ejecutar();
        var antes = await Conteos(cadena);

        await Escalar<int>(cadena, "DELETE FROM Seguridad.HistorialSeeders; SELECT 0");
        await Crear(cadena).EjecutarAsync();

        (await Conteos(cadena)).ShouldBe(antes);
    }

    private async Task<string> Ejecutar()
    {
        Directory.Exists(_carpetaSeeders).ShouldBeTrue();
        var cadena = fixture.CrearCadenaConexionBaseNueva();
        await Crear(cadena).EjecutarAsync();
        return cadena;
    }

    private static EjecutorSeeders Crear(string cadena)
    {
        return new EjecutorSeeders(cadena, _carpetaSeeders, 0.001m, NullLogger.Instance);
    }

    private static Task<int> ContarServicios(string cadena, string tipo)
    {
        return Escalar<int>(cadena, $"SELECT COUNT(*) FROM ARS.Servicios s INNER JOIN ARS.TiposServicios t ON t.Id = s.IdTipoServicio WHERE t.Codigo = N'{tipo}'");
    }

    private static async Task<string> Conteos(string cadena)
    {
        var tablas = new[]
        {
            "Localidades.Paises", "Localidades.Regiones", "Localidades.Provincias", "Localidades.Municipios", "Localidades.Distritos",
            "Localidades.Secciones", "Localidades.Barrios", "Localidades.SubBarrios", "Relaciones.TipoTelefonos", "Relaciones.TipoDirecciones",
            "ARS.TipoAfiliados", "ARS.TiposPrestadores", "ARS.TiposServicios", "ARS.TiposPrestadoresTiposServicios", "ARS.ReglasDistribucion", "ARS.Servicios"
        };
        var resultados = new List<int>();
        foreach (var tabla in tablas)
        {
            resultados.Add(await Escalar<int>(cadena, $"SELECT COUNT(*) FROM {tabla}"));
        }
        return string.Join(",", resultados);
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
