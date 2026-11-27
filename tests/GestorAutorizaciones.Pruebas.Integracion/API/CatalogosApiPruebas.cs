using System.Net;
using System.Text.Json;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Microsoft.Data.SqlClient;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.API;

[Collection("Sql")]
public sealed class CatalogosApiPruebas(ContenedorSqlFixture fixture) : IAsyncLifetime
{
    private const string RUTA = "/api/v1";

    private FabricaApiPruebas _fabrica = null!;

    public async Task InitializeAsync()
    {
        _fabrica = await FabricaApiPruebas.CrearAsync(fixture);
    }

    public async Task DisposeAsync()
    {
        await _fabrica.DisposeAsync();
    }

    [Fact]
    public async Task Afiliados_por_numero()
    {
        var (numero, _, idAfiliado) = await LeerAfiliadoAsync();
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}/afiliados?texto={numero}");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var cuerpo = await LeerAsync(respuesta);
        var datos = cuerpo.GetProperty("datos");
        var elementos = datos.GetProperty("elementos");
        elementos.GetArrayLength().ShouldBe(1);
        var afiliado = elementos[0];
        afiliado.GetProperty("id").GetGuid().ShouldBe(idAfiliado);
        afiliado.GetProperty("numeroAfiliado").GetString().ShouldBe(numero);
        afiliado.GetProperty("nombreCompleto").GetString().ShouldNotBeNullOrWhiteSpace();
        afiliado.GetProperty("codigoTipoAfiliado").GetString().ShouldNotBeNullOrWhiteSpace();
        datos.GetProperty("indicePagina").GetInt32().ShouldBe(1);
        datos.GetProperty("tieneMas").GetBoolean().ShouldBeFalse();
        datos.GetProperty("totalElementos").ValueKind.ShouldBe(JsonValueKind.Null);
    }

    [Fact]
    public async Task Afiliados_por_documento()
    {
        var (_, documento, idAfiliado) = await LeerAfiliadoAsync();
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}/afiliados?texto={documento}");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var elementos = (await LeerAsync(respuesta)).GetProperty("datos").GetProperty("elementos");
        elementos.EnumerateArray().ShouldContain(e => e.GetProperty("id").GetGuid() == idAfiliado);
        elementos.EnumerateArray().ShouldAllBe(e => e.GetProperty("numeroDocumento").GetString() == documento);
    }

    [Fact]
    public async Task Servicios_filtrados_por_tipo()
    {
        var idTipo = await LeerIdTipoServicioAsync();
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}/servicios?idTipoServicio={idTipo}&tamanioPagina=200");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var elementos = (await LeerAsync(respuesta)).GetProperty("datos").GetProperty("elementos");
        elementos.GetArrayLength().ShouldBeGreaterThan(0);
        var codigos = elementos.EnumerateArray().Select(e => e.GetProperty("codigoTipoServicio").GetString()).Distinct().ToList();
        codigos.Count.ShouldBe(1);
        var tipos = (await LeerAsync(await cliente.GetAsync($"{RUTA}/tipos-servicios"))).GetProperty("datos");
        tipos.EnumerateArray().Single(t => t.GetProperty("id").GetGuid() == idTipo).GetProperty("codigo").GetString().ShouldBe(codigos[0]);
    }

    [Fact]
    public async Task Tipos_servicios_devuelve_6()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}/tipos-servicios");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await LeerAsync(respuesta)).GetProperty("datos").GetArrayLength().ShouldBe(6);
    }

    [Fact]
    public async Task TamanioPagina_201_devuelve_400()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}/afiliados?tamanioPagina=201");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var cuerpo = await LeerAsync(respuesta);
        cuerpo.GetProperty("errores").TryGetProperty("tamanioPagina", out _).ShouldBeTrue();
    }

    [Theory]
    [InlineData("indicePagina=0")]
    [InlineData("indicePagina=-3")]
    [InlineData("indicePagina=2147483647&tamanioPagina=200")]
    [InlineData("indicePagina=100001")]
    public async Task Indice_pagina_invalido_devuelve_400(string consulta)
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}/afiliados?{consulta}");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest, await respuesta.Content.ReadAsStringAsync());
        (await LeerAsync(respuesta)).GetProperty("errores").TryGetProperty("indicePagina", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Prestadores_por_prefijo_de_nombre_devuelve_coincidencias()
    {
        await using var conexion = new SqlConnection(_fabrica.CadenaConexion);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(
            "SELECT TOP 1 COALESCE(p.Nombre, e.Nombre) FROM ARS.Prestadores pr JOIN Relaciones.Contactos c ON c.Id = pr.IdContacto LEFT JOIN Relaciones.Personas p ON p.Id = c.IdPersona LEFT JOIN Relaciones.Empresas e ON e.Id = c.IdEmpresa ORDER BY pr.NumeroPrestador",
            conexion);
        var nombre = ((string)(await comando.ExecuteScalarAsync())!).Trim();
        var inicio = nombre[..Math.Min(3, nombre.Length)];
        var prefijo = Uri.EscapeDataString(inicio);
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}/prestadores?texto={prefijo}&tamanioPagina=200");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var elementos = (await LeerAsync(respuesta)).GetProperty("datos").GetProperty("elementos");
        elementos.GetArrayLength().ShouldBeGreaterThan(0);
        elementos.EnumerateArray().ShouldContain(e => e.GetProperty("nombre").GetString()!.StartsWith(inicio, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Busqueda_sin_resultados_devuelve_lista_vacia()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}/afiliados?texto=ZZZ-NO-EXISTE-999");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var datos = (await LeerAsync(respuesta)).GetProperty("datos");
        datos.GetProperty("elementos").GetArrayLength().ShouldBe(0);
        datos.GetProperty("tieneMas").GetBoolean().ShouldBeFalse();
    }

    [Theory]
    [InlineData("prestadores")]
    [InlineData("intermediarios")]
    [InlineData("contratantes")]
    [InlineData("servicios")]
    [InlineData("tipos-prestadores")]
    public async Task Rutas_restantes_devuelven_200_con_nombres(string ruta)
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}/{ruta}?tamanioPagina=2");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK, await respuesta.Content.ReadAsStringAsync());
        var datos = (await LeerAsync(respuesta)).GetProperty("datos");
        var elementos = datos.ValueKind == JsonValueKind.Array ? datos : datos.GetProperty("elementos");
        elementos.GetArrayLength().ShouldBeGreaterThan(0);
        if (ruta is "prestadores" or "intermediarios" or "contratantes")
        {
            elementos.EnumerateArray().ShouldAllBe(e => !string.IsNullOrWhiteSpace(e.GetProperty("nombre").GetString()));
        }
    }

    [Fact]
    public async Task Paginacion_por_indice_avanza_sin_repetir()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        var primera = (await LeerAsync(await cliente.GetAsync($"{RUTA}/afiliados?indicePagina=1&tamanioPagina=3"))).GetProperty("datos");
        var segunda = (await LeerAsync(await cliente.GetAsync($"{RUTA}/afiliados?indicePagina=2&tamanioPagina=3"))).GetProperty("datos");

        primera.GetProperty("tieneMas").GetBoolean().ShouldBeTrue();
        var idsPrimera = primera.GetProperty("elementos").EnumerateArray().Select(e => e.GetProperty("id").GetGuid()).ToList();
        var idsSegunda = segunda.GetProperty("elementos").EnumerateArray().Select(e => e.GetProperty("id").GetGuid()).ToList();
        idsPrimera.Count.ShouldBe(3);
        idsSegunda.Count.ShouldBe(3);
        idsPrimera.Intersect(idsSegunda).ShouldBeEmpty();
        segunda.GetProperty("indicePagina").GetInt32().ShouldBe(2);
    }

    [Fact]
    public async Task Sin_autenticacion_devuelve_401()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync($"{RUTA}/tipos-servicios");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    private async Task<(string Numero, string Documento, Guid Id)> LeerAfiliadoAsync()
    {
        await using var conexion = new SqlConnection(_fabrica.CadenaConexion);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(
            "SELECT TOP 1 a.NumeroAfiliado, p.NumeroDocumento, a.Id FROM ARS.Afiliados a JOIN Relaciones.Personas p ON p.Id = a.IdPersona ORDER BY a.NumeroAfiliado",
            conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        (await lector.ReadAsync()).ShouldBeTrue();
        return (lector.GetString(0).Trim(), lector.GetString(1).Trim(), lector.GetGuid(2));
    }

    private async Task<Guid> LeerIdTipoServicioAsync()
    {
        await using var conexion = new SqlConnection(_fabrica.CadenaConexion);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand("SELECT TOP 1 IdTipoServicio FROM ARS.Servicios GROUP BY IdTipoServicio ORDER BY COUNT(*) DESC", conexion);
        return (Guid)(await comando.ExecuteScalarAsync())!;
    }

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta)
    {
        var texto = await respuesta.Content.ReadAsStringAsync();
        using var documento = JsonDocument.Parse(texto);
        return documento.RootElement.Clone();
    }
}
