using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using GestorAutorizaciones.Aplicacion.Eventos.ARS;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.API;

[Collection("Sql")]
public sealed class AutorizacionesApiPruebas(ContenedorSqlFixture fixture) : IAsyncLifetime
{
    private const string RUTA = "/api/v1/autorizaciones";
    private const string CONSULTA_PRESTADOR_Y_SERVICIOS = """
        SELECT TOP 2 pr.Id, s.Id
        FROM ARS.Prestadores pr
        JOIN ARS.TiposPrestadoresTiposServicios t ON t.IdTipoPrestador = pr.IdTipoPrestador AND t.Activo = 1
        JOIN ARS.Servicios s ON s.IdTipoServicio = t.IdTipoServicio AND s.Activo = 1
        WHERE pr.Activo = 1 AND pr.Id = (
            SELECT TOP 1 p2.Id
            FROM ARS.Prestadores p2
            JOIN ARS.TiposPrestadoresTiposServicios t2 ON t2.IdTipoPrestador = p2.IdTipoPrestador AND t2.Activo = 1
            JOIN ARS.Servicios s2 ON s2.IdTipoServicio = t2.IdTipoServicio AND s2.Activo = 1
            WHERE p2.Activo = 1
            GROUP BY p2.Id
            HAVING COUNT(*) >= 2
            ORDER BY p2.Id)
        ORDER BY s.Id
        """;
    private const string CONSULTA_AFILIADO = """
        SELECT TOP 1 af.Id
        FROM ARS.Afiliados af
        JOIN ARS.Contratantes c ON c.Id = af.IdContratante AND c.Activo = 1
        WHERE af.Activo = 1
        ORDER BY af.Id
        """;
    private const string CONSULTA_INTERMEDIARIO = "SELECT TOP 1 Id FROM ARS.Intermediarios WHERE Activo = 1 ORDER BY Id";

    private FabricaApiPruebas _fabrica = null!;
    private Referencias _referencias = null!;

    public async Task InitializeAsync()
    {
        _fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        _referencias = await LeerReferenciasAsync(_fabrica.CadenaConexion);
    }

    public async Task DisposeAsync()
    {
        await _fabrica.DisposeAsync();
    }

    [Fact]
    public async Task Crear_devuelve_201_Location_y_ETag()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await PublicarAsync(cliente, Guid.NewGuid(), CuerpoCrear(1500.25m));

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Created, await respuesta.Content.ReadAsStringAsync());
        var cuerpo = await LeerAsync(respuesta);
        var datos = cuerpo.GetProperty("datos");
        var id = datos.GetProperty("id").GetGuid();
        var version = datos.GetProperty("version").GetString();
        respuesta.Headers.Location.ShouldNotBeNull();
        respuesta.Headers.Location.ToString().ShouldEndWith($"{RUTA}/{id}", Case.Insensitive);
        respuesta.Headers.ETag.ShouldNotBeNull();
        respuesta.Headers.ETag.Tag.ShouldBe($"\"{version}\"");
        respuesta.Headers.ETag.IsWeak.ShouldBeFalse();
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(201);
        cuerpo.GetProperty("traceId").GetString().ShouldNotBeNullOrEmpty();
        datos.GetProperty("idAfiliado").GetGuid().ShouldBe(_referencias.IdAfiliado);
        datos.GetProperty("montoReclamadoTotal").GetDecimal().ShouldBe(1500.25m);
        (await _fabrica.Harness.SeEntregoAsync<AutorizacionCreada>(
            e => e.IdAutorizacion == id && e.Usuario == "admin")).ShouldBeTrue();

        using var obtenida = await cliente.GetAsync(respuesta.Headers.Location);
        obtenida.StatusCode.ShouldBe(HttpStatusCode.OK);
        obtenida.Headers.ETag!.Tag.ShouldBe($"\"{version}\"");
    }

    [Fact]
    public async Task Crear_sin_Idempotency_Key_devuelve_400()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await PublicarAsync(cliente, null, CuerpoCrear(100m));

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var cuerpo = await LeerAsync(respuesta);
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(400);
        cuerpo.GetProperty("errores").TryGetProperty("Idempotency-Key", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Crear_repetida_devuelve_200_misma_autorizacion()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");
        var clave = Guid.NewGuid();

        using var primera = await PublicarAsync(cliente, clave, CuerpoCrear(320.10m));
        using var segunda = await PublicarAsync(cliente, clave, CuerpoCrear(320.10m));

        primera.StatusCode.ShouldBe(HttpStatusCode.Created);
        segunda.StatusCode.ShouldBe(HttpStatusCode.OK);
        var idPrimera = (await LeerAsync(primera)).GetProperty("datos").GetProperty("id").GetGuid();
        var datosSegunda = (await LeerAsync(segunda)).GetProperty("datos");
        datosSegunda.GetProperty("id").GetGuid().ShouldBe(idPrimera);
        segunda.Headers.ETag!.Tag.ShouldBe($"\"{datosSegunda.GetProperty("version").GetString()}\"");
        (await ContarPorClaveAsync(clave)).ShouldBe(1);
    }

    [Fact]
    public async Task Crear_con_misma_clave_y_otro_cuerpo_devuelve_409()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");
        var clave = Guid.NewGuid();

        using var primera = await PublicarAsync(cliente, clave, CuerpoCrear(50m));
        using var segunda = await PublicarAsync(cliente, clave, CuerpoCrear(51m));

        primera.StatusCode.ShouldBe(HttpStatusCode.Created);
        segunda.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await LeerAsync(segunda)).GetProperty("codigoStatus").GetInt32().ShouldBe(409);
    }

    [Fact]
    public async Task Crear_concurrente_con_misma_clave_crea_una_sola()
    {
        var clave = Guid.NewGuid();
        var cuerpo = CuerpoCrear(777.77m);
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        var tareas = Enumerable.Range(0, 10).Select(async _ =>
        {
            using var respuesta = await PublicarAsync(cliente, clave, cuerpo);
            var json = await LeerAsync(respuesta);
            return (respuesta.StatusCode, Id: json.TryGetProperty("datos", out var datos) && datos.ValueKind == JsonValueKind.Object
                ? datos.GetProperty("id").GetGuid()
                : Guid.Empty);
        });
        var resultados = await Task.WhenAll(tareas);

        resultados.Count(r => r.StatusCode == HttpStatusCode.Created).ShouldBe(1);
        resultados.Count(r => r.StatusCode == HttpStatusCode.OK).ShouldBe(9);
        resultados.Select(r => r.Id).Distinct().Count().ShouldBe(1);
        resultados[0].Id.ShouldNotBe(Guid.Empty);
        (await ContarPorClaveAsync(clave)).ShouldBe(1);
    }

    [Fact]
    public async Task Crear_con_Guid_invalido_en_cuerpo_devuelve_400_formato_base()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");
        var json = $$"""
            {"idAfiliado":"no-es-un-guid","idPrestador":"{{_referencias.IdPrestador}}","idIntermediario":"{{_referencias.IdIntermediario}}","detalles":[{"idServicio":"{{_referencias.IdServicio}}","montoReclamado":10}]}
            """;
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, RUTA)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        solicitud.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());

        using var respuesta = await cliente.SendAsync(solicitud);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var cuerpo = await LeerAsync(respuesta);
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(400);
        cuerpo.GetProperty("mensaje").GetString().ShouldNotBeNullOrEmpty();
        cuerpo.GetProperty("errores").TryGetProperty("idAfiliado", out _).ShouldBeTrue();
        cuerpo.GetProperty("traceId").GetString().ShouldNotBeNullOrEmpty();
        cuerpo.TryGetProperty("title", out _).ShouldBeFalse();
    }

    [Fact]
    public async Task Crear_con_text_plain_devuelve_415_con_formato_base()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, RUTA)
        {
            Content = new StringContent("hola", Encoding.UTF8, "text/plain")
        };
        solicitud.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());

        using var respuesta = await cliente.SendAsync(solicitud);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.UnsupportedMediaType);
        var cuerpo = await LeerAsync(respuesta);
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(415);
        cuerpo.GetProperty("traceId").GetString().ShouldNotBeNullOrEmpty();
        cuerpo.TryGetProperty("title", out _).ShouldBeFalse();
    }

    [Fact]
    public async Task Validacion_de_FluentValidation_devuelve_claves_camelCase()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await PublicarAsync(cliente, Guid.NewGuid(), CuerpoCrear(-5m));

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var claves = (await LeerAsync(respuesta)).GetProperty("errores").EnumerateObject().Select(p => p.Name).ToList();
        claves.ShouldContain("detalles[0].montoReclamado");
        claves.ShouldAllBe(c => char.IsLower(c[0]));
    }

    [Fact]
    public async Task Obtener_inexistente_devuelve_404()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}/{Guid.NewGuid()}");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var cuerpo = await LeerAsync(respuesta);
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(404);
        cuerpo.GetProperty("mensaje").GetString().ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task Actualizar_sin_If_Match_devuelve_400()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");
        var (id, _) = await CrearAsync(cliente);

        using var respuesta = await ActualizarAsync(cliente, id, null, 400m);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await LeerAsync(respuesta)).GetProperty("errores").TryGetProperty("If-Match", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Actualizar_con_If_Match_sin_comillas_devuelve_400()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");
        var (id, version) = await CrearAsync(cliente);

        using var respuesta = await ActualizarAsync(cliente, id, version, 400m);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await LeerAsync(respuesta)).GetProperty("errores").TryGetProperty("If-Match", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Actualizar_con_ETag_viejo_devuelve_409()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");
        var (id, version) = await CrearAsync(cliente);

        using var primera = await ActualizarAsync(cliente, id, $"\"{version}\"", 400m);
        using var segunda = await ActualizarAsync(cliente, id, $"W/\"{version}\"", 500m);

        primera.StatusCode.ShouldBe(HttpStatusCode.OK);
        var nuevaVersion = (await LeerAsync(primera)).GetProperty("datos").GetProperty("version").GetString();
        nuevaVersion.ShouldNotBe(version);
        primera.Headers.ETag!.Tag.ShouldBe($"\"{nuevaVersion}\"");
        segunda.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await LeerAsync(segunda)).GetProperty("codigoStatus").GetInt32().ShouldBe(409);
    }

    [Fact]
    public async Task Actualizar_solo_detalles_con_mismos_totales_cambia_ETag_y_el_viejo_da_409()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");
        var (id, version) = await CrearAsync(cliente);
        using var primera = await ActualizarAsync(cliente, id, $"\"{version}\"", 400m);
        primera.StatusCode.ShouldBe(HttpStatusCode.OK);
        var versionPrimera = (await LeerAsync(primera)).GetProperty("datos").GetProperty("version").GetString()!;

        using var segunda = await ActualizarAsync(cliente, id, $"\"{versionPrimera}\"", 400m);
        using var conVersionVieja = await ActualizarAsync(cliente, id, $"\"{versionPrimera}\"", 400m);

        segunda.StatusCode.ShouldBe(HttpStatusCode.OK);
        var datosSegunda = (await LeerAsync(segunda)).GetProperty("datos");
        datosSegunda.GetProperty("montoReclamadoTotal").GetDecimal().ShouldBe(410m);
        var versionSegunda = datosSegunda.GetProperty("version").GetString();
        versionSegunda.ShouldNotBe(versionPrimera);
        segunda.Headers.ETag!.Tag.ShouldBe($"\"{versionSegunda}\"");
        conVersionVieja.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Inactivar_y_luego_actualizar_devuelve_409()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");
        var (id, version) = await CrearAsync(cliente);
        using var solicitudInactivar = new HttpRequestMessage(HttpMethod.Post, $"{RUTA}/{id}/inactivacion")
        {
            Content = JsonContent.Create(new { motivo = "Solicitud del prestador" })
        };
        solicitudInactivar.Headers.TryAddWithoutValidation("If-Match", $"\"{version}\"");

        using var inactivada = await cliente.SendAsync(solicitudInactivar);
        inactivada.StatusCode.ShouldBe(HttpStatusCode.OK);
        var datos = (await LeerAsync(inactivada)).GetProperty("datos");
        datos.GetProperty("activo").GetBoolean().ShouldBeFalse();
        var nuevaVersion = datos.GetProperty("version").GetString();
        inactivada.Headers.ETag!.Tag.ShouldBe($"\"{nuevaVersion}\"");

        using var actualizada = await ActualizarAsync(cliente, id, $"\"{nuevaVersion}\"", 400m);

        actualizada.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Listar_con_cursor_basura_devuelve_400()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}?cursor=basura!!&tamanioPagina=10");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await LeerAsync(respuesta)).GetProperty("errores").TryGetProperty("cursor", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Listar_devuelve_pagina_con_cursor()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"{RUTA}?tamanioPagina=5");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var datos = (await LeerAsync(respuesta)).GetProperty("datos");
        datos.GetProperty("elementos").GetArrayLength().ShouldBe(5);
        datos.GetProperty("tieneMas").GetBoolean().ShouldBeTrue();
        datos.GetProperty("cursorSiguiente").GetString().ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task Toda_respuesta_trae_TraceId()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");
        using var anonimo = _fabrica.CrearClienteAnonimo();

        using var exito = await cliente.GetAsync($"{RUTA}?tamanioPagina=1");
        using var noEncontrado = await cliente.GetAsync($"{RUTA}/{Guid.NewGuid()}");
        using var invalido = await cliente.GetAsync($"{RUTA}?tamanioPagina=0");
        using var sinAutenticar = await anonimo.GetAsync(RUTA);

        exito.StatusCode.ShouldBe(HttpStatusCode.OK);
        noEncontrado.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        invalido.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        sinAutenticar.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        foreach (var respuesta in new[] { exito, noEncontrado, invalido, sinAutenticar })
        {
            var cuerpo = await LeerAsync(respuesta);
            cuerpo.GetProperty("traceId").GetString().ShouldNotBeNullOrEmpty();
            cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe((int)respuesta.StatusCode);
        }
    }

    [Fact]
    public async Task OpenApi_en_Development_declara_esquema_Bearer_y_Scalar()
    {
        using var fabricaDesarrollo = _fabrica.WithWebHostBuilder(constructor => constructor.UseEnvironment("Development"));
        using var cliente = fabricaDesarrollo.CreateClient();

        using var documento = JsonDocument.Parse(await cliente.GetStringAsync("/openapi/v1.json"));
        using var scalar = await cliente.GetAsync("/scalar/v1");

        var raiz = documento.RootElement;
        raiz.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer").GetProperty("scheme").GetString().ShouldBe("bearer");
        raiz.GetProperty("security")[0].TryGetProperty("Bearer", out _).ShouldBeTrue();
        raiz.GetProperty("paths").TryGetProperty("/api/v1/autorizaciones/{id}/inactivacion", out _).ShouldBeTrue();
        EncabezadoRequerido(raiz, "/api/v1/autorizaciones", "post", "Idempotency-Key").ShouldBeTrue();
        EncabezadoRequerido(raiz, "/api/v1/autorizaciones/{id}", "put", "If-Match").ShouldBeTrue();
        EncabezadoRequerido(raiz, "/api/v1/autorizaciones/{id}/inactivacion", "post", "If-Match").ShouldBeTrue();
        EncabezadoRequerido(raiz, "/api/v1/autorizaciones/{id}", "get", "If-Match").ShouldBeFalse();
        scalar.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    private static bool EncabezadoRequerido(JsonElement raiz, string ruta, string metodo, string nombre)
    {
        var operacion = raiz.GetProperty("paths").GetProperty(ruta).GetProperty(metodo);
        return operacion.TryGetProperty("parameters", out var parametros)
            && parametros.EnumerateArray().Any(p =>
                p.GetProperty("name").GetString() == nombre
                && p.GetProperty("in").GetString() == "header"
                && p.GetProperty("required").GetBoolean());
    }

    private object CuerpoCrear(decimal monto) => new
    {
        idAfiliado = _referencias.IdAfiliado,
        idPrestador = _referencias.IdPrestador,
        idIntermediario = _referencias.IdIntermediario,
        detalles = new[] { new { idServicio = _referencias.IdServicio, montoReclamado = monto } }
    };

    private static async Task<HttpResponseMessage> PublicarAsync(HttpClient cliente, Guid? clave, object cuerpo)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, RUTA) { Content = JsonContent.Create(cuerpo) };
        if (clave is not null)
        {
            solicitud.Headers.Add("Idempotency-Key", clave.Value.ToString());
        }

        return await cliente.SendAsync(solicitud);
    }

    private async Task<(Guid Id, string Version)> CrearAsync(HttpClient cliente)
    {
        using var respuesta = await PublicarAsync(cliente, Guid.NewGuid(), CuerpoCrear(250m));
        respuesta.StatusCode.ShouldBe(HttpStatusCode.Created, await respuesta.Content.ReadAsStringAsync());
        var datos = (await LeerAsync(respuesta)).GetProperty("datos");
        return (datos.GetProperty("id").GetGuid(), datos.GetProperty("version").GetString()!);
    }

    private async Task<HttpResponseMessage> ActualizarAsync(HttpClient cliente, Guid id, string? ifMatch, decimal monto)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"{RUTA}/{id}")
        {
            Content = JsonContent.Create(new
            {
                idPrestador = _referencias.IdPrestador,
                idIntermediario = _referencias.IdIntermediario,
                detalles = new[]
                {
                    new { idServicio = _referencias.IdServicio, montoReclamado = monto },
                    new { idServicio = _referencias.IdServicioAlterno, montoReclamado = 10m }
                }
            })
        };
        if (ifMatch is not null)
        {
            solicitud.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        }

        return await cliente.SendAsync(solicitud);
    }

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta)
    {
        var texto = await respuesta.Content.ReadAsStringAsync();
        using var documento = JsonDocument.Parse(texto);
        return documento.RootElement.Clone();
    }

    private async Task<int> ContarPorClaveAsync(Guid clave)
    {
        await using var conexion = new SqlConnection(_fabrica.CadenaConexion);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand("SELECT COUNT(*) FROM ARS.Autorizaciones WHERE ClaveIdempotencia = @Clave", conexion);
        comando.Parameters.AddWithValue("@Clave", clave);
        return (int)(await comando.ExecuteScalarAsync())!;
    }

    internal static async Task<Referencias> LeerReferenciasAsync(string cadena)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        var servicios = new List<(Guid IdPrestador, Guid IdServicio)>();
        await using (var comando = new SqlCommand(CONSULTA_PRESTADOR_Y_SERVICIOS, conexion))
        await using (var lector = await comando.ExecuteReaderAsync())
        {
            while (await lector.ReadAsync())
            {
                servicios.Add((lector.GetGuid(0), lector.GetGuid(1)));
            }
        }

        servicios.Count.ShouldBe(2);
        await using var comandoAfiliado = new SqlCommand(CONSULTA_AFILIADO, conexion);
        var idAfiliado = (Guid)(await comandoAfiliado.ExecuteScalarAsync())!;
        await using var comandoIntermediario = new SqlCommand(CONSULTA_INTERMEDIARIO, conexion);
        var idIntermediario = (Guid)(await comandoIntermediario.ExecuteScalarAsync())!;
        return new Referencias(idAfiliado, servicios[0].IdPrestador, idIntermediario, servicios[0].IdServicio, servicios[1].IdServicio);
    }

    internal sealed record Referencias(Guid IdAfiliado, Guid IdPrestador, Guid IdIntermediario, Guid IdServicio, Guid IdServicioAlterno);
}
