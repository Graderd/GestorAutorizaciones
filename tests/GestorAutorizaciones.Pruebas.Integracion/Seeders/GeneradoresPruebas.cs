using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using GestorAutorizaciones.Aplicacion.Utilidades;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using GestorAutorizaciones.Seeders;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Seeders;

[Collection("Sql")]
public sealed class GeneradoresPruebas(ContenedorSqlFixture fixture)
{
    private const decimal ESCALA = 0.001m;
    private static readonly string _carpetaSeeders = Path.Combine(AppContext.BaseDirectory, "Seeders");
    private static readonly SemaphoreSlim _candado = new(1, 1);
    private static string? _cadenaCompartida;

    [Fact]
    public async Task Conteos_respetan_escala()
    {
        var cadena = await ObtenerBaseGenerada();

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Relaciones.Personas")).ShouldBe(1000);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Relaciones.Empresas")).ShouldBe(500);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Relaciones.Contactos")).ShouldBe(1500);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.Afiliados")).ShouldBe(500);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.Prestadores")).ShouldBe(10);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.Intermediarios")).ShouldBe(20);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.Contratantes")).ShouldBe(14);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.Autorizaciones")).ShouldBe(2000);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.AutorizacionesDetalle")).ShouldBeInRange(2000, 8000);
    }

    [Fact]
    public async Task Todas_las_cedulas_son_validas()
    {
        var cadena = await ObtenerBaseGenerada();

        var cedulas = await Listar(cadena, "SELECT NumeroDocumento FROM Relaciones.Personas");

        cedulas.Count.ShouldBe(1000);
        cedulas.Where(cedula => !ValidadorCedula.EsValida(cedula)).ShouldBeEmpty();
        cedulas.Select(cedula => int.Parse(cedula[..3], CultureInfo.InvariantCulture)).ShouldAllBe(prefijo => prefijo >= 1 && prefijo <= 120);
    }

    [Fact]
    public async Task Todos_los_rnc_son_validos()
    {
        var cadena = await ObtenerBaseGenerada();

        var rncs = await Listar(cadena, "SELECT RNC FROM Relaciones.Empresas");

        rncs.Count.ShouldBe(500);
        rncs.Where(rnc => !ValidadorRnc.EsValido(rnc)).ShouldBeEmpty();
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Relaciones.Empresas WHERE Nombre NOT LIKE N'% SRL' AND Nombre NOT LIKE N'% SA' AND Nombre NOT LIKE N'% CXP'")).ShouldBe(0);
    }

    [Fact]
    public async Task Ningun_menor_es_titular()
    {
        var cadena = await ObtenerBaseGenerada();

        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM ARS.Afiliados a
            INNER JOIN ARS.TipoAfiliados t ON t.Id = a.IdTipoAfiliado
            WHERE t.Codigo = N'TITULAR'
            """)).ShouldBe(300);
        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM ARS.Afiliados a
            INNER JOIN ARS.TipoAfiliados t ON t.Id = a.IdTipoAfiliado
            INNER JOIN Relaciones.Personas p ON p.Id = a.IdPersona
            WHERE t.Codigo = N'TITULAR'
              AND (a.IdTitular IS NOT NULL OR p.FechaNacimiento > DATEADD(YEAR, -18, CAST(SYSUTCDATETIME() AS date)))
            """)).ShouldBe(0);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Relaciones.Personas WHERE FechaNacimiento > DATEADD(YEAR, -18, CAST(SYSUTCDATETIME() AS date))")).ShouldBe(500);
    }

    [Fact]
    public async Task Dependientes_comparten_contratante_con_titular()
    {
        var cadena = await ObtenerBaseGenerada();

        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM ARS.Afiliados a
            INNER JOIN ARS.TipoAfiliados t ON t.Id = a.IdTipoAfiliado
            WHERE t.Codigo = N'DEPENDIENTE' AND a.IdTitular IS NOT NULL
            """)).ShouldBe(200);
        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM ARS.Afiliados d
            INNER JOIN ARS.TipoAfiliados t ON t.Id = d.IdTipoAfiliado
            LEFT JOIN ARS.Afiliados ti ON ti.Id = d.IdTitular
            WHERE t.Codigo = N'DEPENDIENTE' AND (ti.Id IS NULL OR ti.IdTitular IS NOT NULL OR ti.IdContratante <> d.IdContratante)
            """)).ShouldBe(0);
    }

    [Fact]
    public async Task Detalles_compatibles_con_prestador()
    {
        var cadena = await ObtenerBaseGenerada();

        (await Escalar<int>(cadena, "SELECT COUNT(DISTINCT IdTipoPrestador) FROM ARS.Prestadores")).ShouldBe(4);
        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM ARS.AutorizacionesDetalle d
            INNER JOIN ARS.Autorizaciones a ON a.Id = d.IdAutorizacion
            INNER JOIN ARS.Prestadores p ON p.Id = a.IdPrestador
            INNER JOIN ARS.Servicios s ON s.Id = d.IdServicio
            WHERE NOT EXISTS (
                SELECT 1 FROM ARS.TiposPrestadoresTiposServicios c
                WHERE c.IdTipoPrestador = p.IdTipoPrestador AND c.IdTipoServicio = s.IdTipoServicio)
            """)).ShouldBe(0);
        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM ARS.Prestadores p
            INNER JOIN ARS.TiposPrestadores t ON t.Id = p.IdTipoPrestador
            INNER JOIN Relaciones.Contactos c ON c.Id = p.IdContacto
            WHERE (t.Codigo = N'MEDICO' AND c.EsPersona = 0) OR (t.Codigo <> N'MEDICO' AND c.EsPersona = 1)
            """)).ShouldBe(0);
    }

    [Fact]
    public async Task Totales_cuadran()
    {
        var cadena = await ObtenerBaseGenerada();

        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM ARS.Autorizaciones a
            CROSS APPLY (
                SELECT SUM(d.MontoReclamado) AS Reclamado, SUM(d.MontoArs) AS Ars, SUM(d.MontoAfiliado) AS Afiliado, COUNT(*) AS Cantidad
                FROM ARS.AutorizacionesDetalle d WHERE d.IdAutorizacion = a.Id) s
            WHERE s.Cantidad NOT BETWEEN 1 AND 4
               OR a.MontoReclamadoTotal <> s.Reclamado OR a.MontoArsTotal <> s.Ars OR a.MontoAfiliadoTotal <> s.Afiliado
            """)).ShouldBe(0);
        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM ARS.AutorizacionesDetalle
            WHERE MontoReclamado NOT BETWEEN 500 AND 150000
               OR PorcentajeCobertura <> 70.00
               OR MontoArs <> ROUND(MontoReclamado * 70.00 / 100, 2)
               OR MontoAfiliado <> MontoReclamado - MontoArs
            """)).ShouldBe(0);
        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM ARS.Autorizaciones a
            INNER JOIN ARS.Afiliados f ON f.Id = a.IdAfiliado
            WHERE a.IdContratante <> f.IdContratante
               OR a.FechaAutorizacion < DATEADD(YEAR, -3, SYSUTCDATETIME())
               OR a.NumeroAutorizacion NOT LIKE N'AUT-[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'
            """)).ShouldBe(0);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.Autorizaciones WHERE Activo = 0 AND MotivoInactivacion = N'Generado para pruebas'")).ShouldBeInRange(40, 160);
    }

    [Fact]
    public async Task Telefonos_unicos()
    {
        var cadena = await ObtenerBaseGenerada();

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Relaciones.Telefonos")).ShouldBe(2000);
        (await Escalar<int>(cadena, "SELECT COUNT(*) - COUNT(DISTINCT NumeroTelefono) FROM Relaciones.Telefonos")).ShouldBe(0);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Relaciones.Telefonos WHERE LEN(NumeroTelefono) <> 10 OR LEFT(NumeroTelefono, 3) NOT IN ('809', '829', '849') OR NumeroTelefono LIKE '%[^0-9]%'")).ShouldBe(0);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Relaciones.Contactos c WHERE NOT EXISTS (SELECT 1 FROM Relaciones.Telefonos t WHERE t.IdContacto = c.Id) OR NOT EXISTS (SELECT 1 FROM Relaciones.Direcciones d WHERE d.IdContacto = c.Id)")).ShouldBe(0);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM ARS.Afiliados a WHERE NOT EXISTS (SELECT 1 FROM Relaciones.Telefonos t WHERE t.IdAfiliado = a.Id) OR NOT EXISTS (SELECT 1 FROM Relaciones.Direcciones d WHERE d.IdAfiliado = a.Id)")).ShouldBe(0);
    }

    private async Task<string> ObtenerBaseGenerada()
    {
        await _candado.WaitAsync();
        try
        {
            if (_cadenaCompartida is null)
            {
                Directory.Exists(_carpetaSeeders).ShouldBeTrue();
                var cadena = fixture.CrearCadenaConexionBaseNueva();
                await new EjecutorSeeders(cadena, _carpetaSeeders, ESCALA, NullLogger.Instance).EjecutarAsync();
                _cadenaCompartida = cadena;
            }

            return _cadenaCompartida;
        }
        finally
        {
            _candado.Release();
        }
    }

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Consultas literales de prueba")]
    private static async Task<T> Escalar<T>(string cadena, string consulta)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(consulta, conexion);
        return (T)(await comando.ExecuteScalarAsync())!;
    }

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Consultas literales de prueba")]
    private static async Task<List<string>> Listar(string cadena, string consulta)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(consulta, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        var valores = new List<string>();
        while (await lector.ReadAsync())
        {
            valores.Add(lector.GetString(0));
        }

        return valores;
    }
}
