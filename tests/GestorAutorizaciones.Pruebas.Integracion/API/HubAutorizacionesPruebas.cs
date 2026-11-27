using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.API;

[Collection("Sql")]
public sealed class HubAutorizacionesPruebas(ContenedorSqlFixture fixture) : IAsyncLifetime
{
    private const string RUTA_HUB = "/hubs/autorizaciones";
    private const string RUTA_AUTORIZACIONES = "/api/v1/autorizaciones";
    private static readonly TimeSpan _espera = TimeSpan.FromSeconds(30);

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
    public async Task Sin_token_no_conecta()
    {
        await using var conexion = CrearConexion(null);

        var excepcion = await Should.ThrowAsync<HttpRequestException>(() => conexion.StartAsync());

        excepcion.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Sin_permiso_Ver_no_conecta()
    {
        var token = await _fabrica.ObtenerTokenComoAsync("analista1");
        await using var conexion = CrearConexion(token);

        var excepcion = await Should.ThrowAsync<HttpRequestException>(() => conexion.StartAsync());

        excepcion.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task El_token_por_query_solo_se_acepta_en_la_ruta_del_hub()
    {
        var token = await _fabrica.ObtenerTokenComoAsync("consultor1");
        using var cliente = _fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync($"{RUTA_AUTORIZACIONES}?tamanioPagina=1&access_token={token}");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Con_consultor1_recibe_AutorizacionCreada()
    {
        var token = await _fabrica.ObtenerTokenComoAsync("consultor1");
        var referencias = await AutorizacionesApiPruebas.LeerReferenciasAsync(_fabrica.CadenaConexion);
        using var admin = await _fabrica.CrearClienteComoAsync("admin");
        var idEsperado = new TaskCompletionSource<Guid>(TaskCreationOptions.RunContinuationsAsynchronously);
        var recibida = new TaskCompletionSource<JsonElement>(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var conexion = CrearConexion(token);
        conexion.On<JsonElement>("AutorizacionCreada", async evento =>
        {
            var id = await idEsperado.Task;
            if (evento.GetProperty("idAutorizacion").GetGuid() == id)
            {
                recibida.TrySetResult(evento);
            }
        });
        await conexion.StartAsync();

        using var solicitud = new HttpRequestMessage(HttpMethod.Post, RUTA_AUTORIZACIONES)
        {
            Content = JsonContent.Create(new
            {
                idAfiliado = referencias.IdAfiliado,
                idPrestador = referencias.IdPrestador,
                idIntermediario = referencias.IdIntermediario,
                detalles = new[] { new { idServicio = referencias.IdServicio, montoReclamado = 88.80m } }
            })
        };
        solicitud.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        using var respuesta = await admin.SendAsync(solicitud);
        respuesta.StatusCode.ShouldBe(HttpStatusCode.Created, await respuesta.Content.ReadAsStringAsync());
        var idCreada = (await respuesta.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("datos").GetProperty("id").GetGuid();
        idEsperado.SetResult(idCreada);

        var evento = await recibida.Task.WaitAsync(_espera);

        evento.GetProperty("montoReclamadoTotal").GetDecimal().ShouldBe(88.80m);
        evento.GetProperty("usuario").GetString().ShouldBe("admin");
    }

    [Fact]
    public async Task Sin_RabbitMq_Host_fuera_de_desarrollo_no_arranca()
    {
        await using var produccion = _fabrica.WithWebHostBuilder(constructor => constructor
            .UseEnvironment("Production")
            .UseSetting("RabbitMq:Host", string.Empty));

        var excepcion = Should.Throw<OptionsValidationException>(() => produccion.CreateClient());

        excepcion.Message.ShouldContain("RabbitMq:Host");
    }

    [Fact]
    public async Task Sin_RabbitMq_Host_en_Development_arranca()
    {
        await using var desarrollo = _fabrica.WithWebHostBuilder(constructor => constructor
            .UseEnvironment("Development")
            .UseSetting("RabbitMq:Host", string.Empty));
        using var cliente = desarrollo.CreateClient();

        using var respuesta = await cliente.GetAsync(RUTA_AUTORIZACIONES);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    private HubConnection CrearConexion(string? token)
    {
        var ruta = token is null ? RUTA_HUB : $"{RUTA_HUB}?access_token={Uri.EscapeDataString(token)}";
        return new HubConnectionBuilder()
            .WithUrl(new Uri(_fabrica.Server.BaseAddress, ruta), opciones =>
            {
                opciones.HttpMessageHandlerFactory = _ => _fabrica.Server.CreateHandler();
                opciones.Transports = HttpTransportType.LongPolling;
            })
            .Build();
    }
}
