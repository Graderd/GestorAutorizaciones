using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Microsoft.Data.SqlClient;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.API;

[Collection("Sql")]
public sealed class AutenticacionApiPruebas(ContenedorSqlFixture fixture) : IAsyncLifetime
{
    private const string RUTA = "/api/v1/autenticacion/iniciar-sesion";
    private const string CONTRASENIA = "Demo#2026";
    private const string CONTRASENIA_ERRONEA = "Incorrecta#2026";
    private const string MENSAJE_GENERICO = "Credenciales invalidas.";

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
    public async Task Login_admin_ok_devuelve_token()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();

        using var respuesta = await Iniciar(cliente, "admin", CONTRASENIA);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var datos = (await Leer(respuesta)).GetProperty("datos");
        var token = datos.GetProperty("token").GetString();
        token.ShouldNotBeNullOrWhiteSpace();
        datos.GetProperty("expiraEn").GetDateTime().ShouldBeGreaterThan(DateTime.UtcNow.AddMinutes(55));

        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var protegida = await cliente.GetAsync("/api/v1/tipos-servicios");
        protegida.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Sin_token_los_endpoints_protegidos_devuelven_401()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();

        using var respuesta = await cliente.GetAsync("/api/v1/tipos-servicios");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Contrasenia_erronea_devuelve_401()
    {
        await RestablecerAsync("supervisor1");
        using var cliente = _fabrica.CrearClienteAnonimo();

        using var respuesta = await Iniciar(cliente, "supervisor1", CONTRASENIA_ERRONEA);

        await VerificarGenerico(respuesta);
        await RestablecerAsync("supervisor1");
    }

    [Fact]
    public async Task Usuario_inexistente_devuelve_el_mismo_401()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();

        using var respuesta = await Iniciar(cliente, "no.existe", CONTRASENIA);

        await VerificarGenerico(respuesta);
    }

    [Fact]
    public async Task Usuario_bloqueado1_devuelve_401()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();

        using var respuesta = await Iniciar(cliente, "bloqueado1", CONTRASENIA);

        await VerificarGenerico(respuesta);
    }

    [Fact]
    public async Task Usuario_inactivo1_devuelve_401()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();

        using var respuesta = await Iniciar(cliente, "inactivo1", CONTRASENIA);

        await VerificarGenerico(respuesta);
    }

    [Fact]
    public async Task Solicitud_sin_credenciales_devuelve_400()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();

        using var respuesta = await Iniciar(cliente, "", "");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errores = (await Leer(respuesta)).GetProperty("errores");
        errores.TryGetProperty("nombreUsuario", out _).ShouldBeTrue();
        errores.TryGetProperty("contrasenia", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Once_intentos_por_minuto_devuelve_429()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();

        for (var intento = 1; intento <= 10; intento++)
        {
            using var permitida = await Iniciar(cliente, "no.existe", CONTRASENIA);
            permitida.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        }

        using var respuesta = await Iniciar(cliente, "no.existe", CONTRASENIA);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        var cuerpo = await Leer(respuesta);
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(429);
        cuerpo.GetProperty("traceId").GetString().ShouldNotBeNullOrWhiteSpace();
        respuesta.Headers.RetryAfter.ShouldNotBeNull();
        respuesta.Headers.RetryAfter.Delta.ShouldNotBeNull();
        respuesta.Headers.RetryAfter.Delta.Value.TotalSeconds.ShouldBeInRange(1, 60);
    }

    [Fact]
    public async Task Encabezado_reenviado_de_origen_no_confiable_no_cambia_la_particion()
    {
        using var cliente = _fabrica.CrearClienteAnonimo();

        for (var intento = 1; intento <= 10; intento++)
        {
            using var solicitud = new HttpRequestMessage(HttpMethod.Post, RUTA)
            {
                Content = JsonContent.Create(new { nombreUsuario = "no.existe", contrasenia = CONTRASENIA })
            };
            solicitud.Headers.Add("X-Forwarded-For", $"203.0.113.{intento}");
            using var permitida = await cliente.SendAsync(solicitud);
            permitida.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        }

        using var ultima = new HttpRequestMessage(HttpMethod.Post, RUTA)
        {
            Content = JsonContent.Create(new { nombreUsuario = "no.existe", contrasenia = CONTRASENIA })
        };
        ultima.Headers.Add("X-Forwarded-For", "203.0.113.200");
        using var respuesta = await cliente.SendAsync(ultima);

        respuesta.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
    }

    [Fact]
    public async Task Cinco_fallos_bloquean_la_cuenta()
    {
        await RestablecerAsync("digitador2");
        using var cliente = _fabrica.CrearClienteAnonimo();

        for (var intento = 1; intento <= 5; intento++)
        {
            using var fallida = await Iniciar(cliente, "digitador2", CONTRASENIA_ERRONEA);
            fallida.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        }

        using var conCredencialesCorrectas = await Iniciar(cliente, "digitador2", CONTRASENIA);

        await VerificarGenerico(conCredencialesCorrectas);
        (await LeerFinBloqueoAsync("digitador2")).ShouldNotBeNull();
        await RestablecerAsync("digitador2");
    }

    private static Task<HttpResponseMessage> Iniciar(HttpClient cliente, string usuario, string contrasenia)
    {
        return cliente.PostAsJsonAsync(RUTA, new { nombreUsuario = usuario, contrasenia });
    }

    private static async Task<JsonElement> Leer(HttpResponseMessage respuesta)
    {
        return await JsonSerializer.DeserializeAsync<JsonElement>(await respuesta.Content.ReadAsStreamAsync());
    }

    private static async Task VerificarGenerico(HttpResponseMessage respuesta)
    {
        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        var cuerpo = await Leer(respuesta);
        cuerpo.GetProperty("mensaje").GetString().ShouldBe(MENSAJE_GENERICO);
        cuerpo.GetProperty("datos").ValueKind.ShouldBe(JsonValueKind.Null);
    }

    private async Task RestablecerAsync(string usuario)
    {
        await using var conexion = new SqlConnection(_fabrica.CadenaConexion);
        await conexion.OpenAsync();
        await using var comando = conexion.CreateCommand();
        comando.CommandText = "UPDATE [Seguridad].[Usuarios] SET FinBloqueo = NULL, IntentosFallidos = 0 WHERE NombreUsuarioNormalizado = @usuario";
        comando.Parameters.AddWithValue("@usuario", usuario.ToUpperInvariant());
        await comando.ExecuteNonQueryAsync();
    }

    private async Task<DateTimeOffset?> LeerFinBloqueoAsync(string usuario)
    {
        await using var conexion = new SqlConnection(_fabrica.CadenaConexion);
        await conexion.OpenAsync();
        await using var comando = conexion.CreateCommand();
        comando.CommandText = "SELECT FinBloqueo FROM [Seguridad].[Usuarios] WHERE NombreUsuarioNormalizado = @usuario";
        comando.Parameters.AddWithValue("@usuario", usuario.ToUpperInvariant());
        var valor = await comando.ExecuteScalarAsync();
        return valor is DateTimeOffset fecha ? fecha : null;
    }
}
