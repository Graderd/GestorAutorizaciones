using System.Diagnostics.CodeAnalysis;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Utilidades;
using GestorAutorizaciones.Dominio.Excepciones;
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
public sealed class ConsultasAutorizacionesPruebas(ContenedorSqlFixture fixture) : IDisposable
{
    private const decimal ESCALA = 0.001m;
    private const int TOTAL = 2000;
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

    [Fact]
    public async Task Primera_pagina_ordenada_desc()
    {
        var consultas = await CrearConsultasAsync();

        var pagina = await consultas.ListarAsync(new FiltroAutorizacionesDto(TamanioPagina: 25), CancellationToken.None);

        pagina.Elementos.Count.ShouldBe(25);
        pagina.TamanioPagina.ShouldBe(25);
        pagina.TieneMas.ShouldBeTrue();
        pagina.CursorSiguiente.ShouldNotBeNull();
        var idsEsperados = await ListarIdsAsync("SELECT TOP 25 Id FROM ARS.Autorizaciones ORDER BY FechaAutorizacion DESC, Id DESC");
        pagina.Elementos.Select(e => e.Id).ToList().ShouldBe(idsEsperados);
        pagina.Elementos.ShouldAllBe(e => e.NombreAfiliado.Length > 1 && e.NombrePrestador.Length > 0 && e.NumeroPrestador.Length > 0);
        var maxima = await EscalarAsync<DateTime>("SELECT MAX(FechaAutorizacion) FROM ARS.Autorizaciones");
        pagina.Elementos[0].FechaAutorizacion.ShouldBe(maxima);
    }

    [Fact]
    public async Task Recorrer_todas_las_paginas_no_repite_ni_salta()
    {
        var consultas = await CrearConsultasAsync();
        var vistos = new List<Guid>();
        string? cursor = null;
        var paginas = 0;

        do
        {
            var pagina = await consultas.ListarAsync(new FiltroAutorizacionesDto(Cursor: cursor, TamanioPagina: 200), CancellationToken.None);
            vistos.AddRange(pagina.Elementos.Select(e => e.Id));
            cursor = pagina.CursorSiguiente;
            paginas++;
            (pagina.TieneMas == (cursor is not null)).ShouldBeTrue();
        }
        while (cursor is not null);

        paginas.ShouldBe(TOTAL / 200);
        vistos.Count.ShouldBe(TOTAL);
        vistos.Distinct().Count().ShouldBe(TOTAL);
        var total = await EscalarAsync<int>("SELECT COUNT(*) FROM ARS.Autorizaciones");
        vistos.Count.ShouldBe(total);
    }

    [Fact]
    public async Task Filtra_por_numero_afiliado()
    {
        var consultas = await CrearConsultasAsync();
        var numero = await EscalarAsync<string>("SELECT TOP 1 af.NumeroAfiliado FROM ARS.Autorizaciones a JOIN ARS.Afiliados af ON af.Id = a.IdAfiliado GROUP BY af.NumeroAfiliado ORDER BY COUNT(*) DESC");
        var esperadas = await EscalarAsync<int>("SELECT COUNT(*) FROM ARS.Autorizaciones a JOIN ARS.Afiliados af ON af.Id = a.IdAfiliado WHERE af.NumeroAfiliado = N'" + numero + "'");

        var pagina = await consultas.ListarAsync(new FiltroAutorizacionesDto(NumeroAfiliado: numero, TamanioPagina: 200), CancellationToken.None);

        esperadas.ShouldBeGreaterThan(0);
        pagina.Elementos.Count.ShouldBe(esperadas);
        pagina.Elementos.ShouldAllBe(e => e.NumeroAfiliado == numero);
        pagina.TieneMas.ShouldBeFalse();
    }

    [Fact]
    public async Task Filtra_por_documento()
    {
        var consultas = await CrearConsultasAsync();
        var documento = await EscalarAsync<string>("SELECT TOP 1 p.NumeroDocumento FROM ARS.Autorizaciones a JOIN ARS.Afiliados af ON af.Id = a.IdAfiliado JOIN Relaciones.Personas p ON p.Id = af.IdPersona GROUP BY p.NumeroDocumento ORDER BY COUNT(*) DESC");
        var esperadas = await EscalarAsync<int>("SELECT COUNT(*) FROM ARS.Autorizaciones a JOIN ARS.Afiliados af ON af.Id = a.IdAfiliado JOIN Relaciones.Personas p ON p.Id = af.IdPersona WHERE p.NumeroDocumento = '" + documento + "'");

        var pagina = await consultas.ListarAsync(new FiltroAutorizacionesDto(NumeroDocumentoAfiliado: documento, TamanioPagina: 200), CancellationToken.None);

        esperadas.ShouldBeGreaterThan(0);
        pagina.Elementos.Count.ShouldBe(esperadas);
        pagina.Elementos.Select(e => e.NumeroAfiliado).Distinct().Count().ShouldBe(1);
    }

    [Fact]
    public async Task Filtra_por_tipo_servicio()
    {
        var consultas = await CrearConsultasAsync();
        var idTipo = await EscalarAsync<Guid>("SELECT TOP 1 s.IdTipoServicio FROM ARS.AutorizacionesDetalle d JOIN ARS.Servicios s ON s.Id = d.IdServicio GROUP BY s.IdTipoServicio ORDER BY COUNT(*) ASC");
        var esperadas = await EscalarAsync<int>("SELECT COUNT(DISTINCT d.IdAutorizacion) FROM ARS.AutorizacionesDetalle d JOIN ARS.Servicios s ON s.Id = d.IdServicio WHERE s.IdTipoServicio = '" + idTipo + "'");

        var recorridas = new List<AutorizacionListadoDto>();
        string? cursor = null;
        do
        {
            var pagina = await consultas.ListarAsync(new FiltroAutorizacionesDto(IdTipoServicio: idTipo, Cursor: cursor, TamanioPagina: 200), CancellationToken.None);
            recorridas.AddRange(pagina.Elementos);
            cursor = pagina.CursorSiguiente;
        }
        while (cursor is not null);

        esperadas.ShouldBeGreaterThan(0);
        esperadas.ShouldBeLessThan(TOTAL);
        recorridas.Count.ShouldBe(esperadas);
        recorridas.Select(e => e.Id).Distinct().Count().ShouldBe(esperadas);
    }

    [Fact]
    public async Task Filtra_por_rango_de_fechas_y_activo()
    {
        var consultas = await CrearConsultasAsync();
        var minima = await EscalarAsync<DateTime>("SELECT MIN(FechaAutorizacion) FROM ARS.Autorizaciones");
        var maxima = await EscalarAsync<DateTime>("SELECT MAX(FechaAutorizacion) FROM ARS.Autorizaciones");
        var desde = minima.AddTicks((maxima - minima).Ticks / 3);
        var hasta = minima.AddTicks((maxima - minima).Ticks * 2 / 3);
        var esperadas = await EscalarAsync<int>("SELECT COUNT(*) FROM ARS.Autorizaciones WHERE Activo = 0 AND FechaAutorizacion >= '" + desde.ToString("O") + "' AND FechaAutorizacion <= '" + hasta.ToString("O") + "'");

        var pagina = await consultas.ListarAsync(new FiltroAutorizacionesDto(FechaDesde: desde, FechaHasta: hasta, Activo: false, TamanioPagina: 200), CancellationToken.None);

        esperadas.ShouldBeGreaterThan(0);
        pagina.Elementos.Count.ShouldBe(esperadas);
        pagina.Elementos.ShouldAllBe(e => !e.Activo && e.FechaAutorizacion >= desde && e.FechaAutorizacion <= hasta);
    }

    [Fact]
    public async Task Ultima_pagina_sin_cursor_siguiente()
    {
        var consultas = await CrearConsultasAsync();
        string? cursor = null;
        UltimaPagina? ultima;

        while (true)
        {
            var pagina = await consultas.ListarAsync(new FiltroAutorizacionesDto(Cursor: cursor, TamanioPagina: 150), CancellationToken.None);
            if (!pagina.TieneMas)
            {
                ultima = new UltimaPagina(pagina.Elementos.Count, pagina.CursorSiguiente);
                break;
            }

            cursor = pagina.CursorSiguiente;
        }

        ultima.CursorSiguiente.ShouldBeNull();
        ultima.Cantidad.ShouldBe(TOTAL % 150);
    }

    [Fact]
    public async Task ObtenerPorId_trae_detalles_y_version()
    {
        var consultas = await CrearConsultasAsync();
        var id = await EscalarAsync<Guid>("SELECT TOP 1 IdAutorizacion FROM ARS.AutorizacionesDetalle GROUP BY IdAutorizacion HAVING COUNT(*) > 1 ORDER BY IdAutorizacion");
        var detallesEsperados = await EscalarAsync<int>("SELECT COUNT(*) FROM ARS.AutorizacionesDetalle WHERE IdAutorizacion = '" + id + "'");

        var dto = await consultas.ObtenerPorIdAsync(id, CancellationToken.None);

        dto.ShouldNotBeNull();
        dto.Id.ShouldBe(id);
        dto.Detalles.Count.ShouldBe(detallesEsperados);
        dto.Detalles.ShouldAllBe(d => d.CodigoServicio.Length > 0 && d.CodigoTipoServicio.Length > 0 && d.DescripcionServicio.Length > 0);
        dto.Detalles.Sum(d => d.MontoReclamado).ShouldBe(dto.MontoReclamadoTotal);
        dto.Version.ShouldNotBeNullOrEmpty();
        Convert.FromBase64String(dto.Version).Length.ShouldBe(8);
        dto.NombreAfiliado.Length.ShouldBeGreaterThan(1);
        dto.NombrePrestador.Length.ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task ObtenerPorId_inexistente_devuelve_nulo()
    {
        var consultas = await CrearConsultasAsync();

        (await consultas.ObtenerPorIdAsync(Guid.NewGuid(), CancellationToken.None)).ShouldBeNull();
    }

    [Fact]
    public async Task Cursor_indecodificable_lanza_validacion()
    {
        var consultas = await CrearConsultasAsync();

        var excepcion = await Should.ThrowAsync<ExcepcionValidacion>(() =>
            consultas.ListarAsync(new FiltroAutorizacionesDto(Cursor: "%%%"), CancellationToken.None));

        excepcion.Errores.ShouldContainKey("Cursor");
    }

    private sealed record UltimaPagina(int Cantidad, string? CursorSiguiente);

    private async Task<ConsultasAutorizaciones> CrearConsultasAsync()
    {
        var cadena = await ObtenerBaseGenerada();
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>().UseSqlServer(cadena).Options;
        var contexto = new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System);
        _contextos.Add(contexto);
        return new ConsultasAutorizaciones(contexto, new Mapper(ConfiguracionMapeos.Crear()));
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
    private async Task<List<Guid>> ListarIdsAsync(string consulta)
    {
        await using var conexion = new SqlConnection(await ObtenerBaseGenerada());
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

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Consultas de prueba armadas con valores leidos de la propia base de pruebas")]
    private async Task<T> EscalarAsync<T>(string consulta)
    {
        await using var conexion = new SqlConnection(await ObtenerBaseGenerada());
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(consulta, conexion);
        return (T)(await comando.ExecuteScalarAsync())!;
    }
}
