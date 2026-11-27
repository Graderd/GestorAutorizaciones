using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.API;

[Collection("Sql")]
public sealed class PermisosApiPruebas(ContenedorSqlFixture fixture) : IAsyncLifetime
{
    private const string RUTA = "/api/v1/autorizaciones";

    private FabricaApiPruebas _fabrica = null!;
    private AutorizacionesApiPruebas.Referencias _referencias = null!;

    public async Task InitializeAsync()
    {
        _fabrica = await FabricaApiPruebas.CrearAsync(fixture);
        _referencias = await AutorizacionesApiPruebas.LeerReferenciasAsync(_fabrica.CadenaConexion);
    }

    public async Task DisposeAsync()
    {
        await _fabrica.DisposeAsync();
    }

    [Fact]
    public async Task Sin_token_devuelve_401()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync(RUTA);

        await VerificarErrorAsync(respuesta, HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Token_expirado_devuelve_401()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _fabrica.GenerarTokenExpirado("admin"));

        using var respuesta = await cliente.GetAsync(RUTA);

        await VerificarErrorAsync(respuesta, HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Consultor_no_puede_crear()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("consultor1");

        using var respuesta = await Crear(cliente);

        await VerificarErrorAsync(respuesta, HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Consultor_puede_listar()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("consultor1");

        using var respuesta = await cliente.GetAsync($"{RUTA}?tamanioPagina=1");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Digitador_puede_crear()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("digitador1");

        using var respuesta = await Crear(cliente);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Created, await respuesta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Digitador_no_puede_inactivar()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("digitador1");

        using var respuesta = await Inactivar(cliente, Guid.NewGuid(), "\"1\"");

        await VerificarErrorAsync(respuesta, HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Supervisor_puede_inactivar()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("supervisor1");
        using var creada = await Crear(cliente);
        creada.StatusCode.ShouldBe(HttpStatusCode.Created, await creada.Content.ReadAsStringAsync());
        var datos = (await Leer(creada)).GetProperty("datos");
        var version = datos.GetProperty("version").GetString();

        using var respuesta = await Inactivar(cliente, datos.GetProperty("id").GetGuid(), $"\"{version}\"");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK, await respuesta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Soporte_no_puede_listar_autorizaciones()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("soporte1");

        using var respuesta = await cliente.GetAsync(RUTA);

        await VerificarErrorAsync(respuesta, HttpStatusCode.Forbidden);
    }

    [Theory]
    [InlineData("afiliados")]
    [InlineData("prestadores")]
    [InlineData("intermediarios")]
    [InlineData("contratantes")]
    [InlineData("servicios")]
    [InlineData("tipos-prestadores")]
    [InlineData("tipos-servicios")]
    public async Task Sin_permisos_no_puede_consultar_catalogos(string catalogo)
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("sinpermisos1");

        using var respuesta = await cliente.GetAsync($"/api/v1/{catalogo}");

        await VerificarErrorAsync(respuesta, HttpStatusCode.Forbidden);
    }

    [Theory]
    [InlineData("afiliados")]
    [InlineData("tipos-prestadores")]
    [InlineData("servicios")]
    public async Task Administrador_consulta_catalogos(string catalogo)
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("admin");

        using var respuesta = await cliente.GetAsync($"/api/v1/{catalogo}");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Integrador_consulta_servicios_pero_no_afiliados()
    {
        using var cliente = await _fabrica.CrearClienteComoAsync("integrador1");

        using var permitido = await cliente.GetAsync("/api/v1/servicios");
        using var denegado = await cliente.GetAsync("/api/v1/afiliados");

        permitido.StatusCode.ShouldBe(HttpStatusCode.OK);
        denegado.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    private static async Task VerificarErrorAsync(HttpResponseMessage respuesta, HttpStatusCode esperado)
    {
        respuesta.StatusCode.ShouldBe(esperado);
        var cuerpo = await Leer(respuesta);
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe((int)esperado);
        cuerpo.GetProperty("traceId").GetString().ShouldNotBeNullOrEmpty();
    }

    private async Task<HttpResponseMessage> Crear(HttpClient cliente)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, RUTA)
        {
            Content = JsonContent.Create(new
            {
                idAfiliado = _referencias.IdAfiliado,
                idPrestador = _referencias.IdPrestador,
                idIntermediario = _referencias.IdIntermediario,
                detalles = new[] { new { idServicio = _referencias.IdServicio, montoReclamado = 250m } }
            })
        };
        solicitud.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        return await cliente.SendAsync(solicitud);
    }

    private static async Task<HttpResponseMessage> Inactivar(HttpClient cliente, Guid id, string version)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, $"{RUTA}/{id}/inactivacion")
        {
            Content = JsonContent.Create(new { motivo = "Solicitud del prestador" })
        };
        solicitud.Headers.TryAddWithoutValidation("If-Match", version);
        return await cliente.SendAsync(solicitud);
    }

    private static async Task<JsonElement> Leer(HttpResponseMessage respuesta)
    {
        return await JsonSerializer.DeserializeAsync<JsonElement>(await respuesta.Content.ReadAsStreamAsync());
    }
}
