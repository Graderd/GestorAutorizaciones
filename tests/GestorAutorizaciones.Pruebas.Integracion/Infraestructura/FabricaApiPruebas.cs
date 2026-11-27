extern alias API;

using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using GestorAutorizaciones.Infraestructura.Extensiones;
using GestorAutorizaciones.Infraestructura.Seguridad;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Seeders;
using MassTransit;
using MassTransit.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace GestorAutorizaciones.Pruebas.Integracion.Infraestructura;

public sealed class FabricaApiPruebas(string cadenaConexion, string? cadenaMongo = null) : WebApplicationFactory<API::Program>
{
    private const string CONTRASENIA_DEMO = "Demo#2026";
    private const decimal ESCALA = 0.001m;
    private static readonly SemaphoreSlim _candado = new(1, 1);
    private static string? _cadenaSembrada;

    private readonly ConcurrentDictionary<string, Task<string>> _tokens = new();

    public string CadenaConexion => cadenaConexion;

    public Action<IServiceCollection>? ConfigurarServicios { get; set; }

    public ITestHarness Harness => Services.GetTestHarness();

    public ColaAuditoriaCaptura ColaAuditoria { get; } = new();

    public const string CLAVE_JWT_PRUEBAS = "clave-jwt-solo-para-pruebas-0123456789-abcdef";

    public const string CLAVE_CIFRADO_PRUEBAS = "UFJVRUJBUy1jbGF2ZS1hZXMtMzItYnl0ZXMtMDEyMzQ=";

    public static async Task<FabricaApiPruebas> CrearAsync(ContenedorSqlFixture fixture, string? cadenaMongo = null)
    {
        await _candado.WaitAsync();
        try
        {
            if (_cadenaSembrada is null)
            {
                var cadena = fixture.CrearCadenaConexionBaseNueva();
                var carpeta = Path.Combine(AppContext.BaseDirectory, "Seeders");
                await new EjecutorSeeders(cadena, carpeta, ESCALA, NullLogger.Instance).EjecutarAsync();
                _cadenaSembrada = cadena;
            }

            return new FabricaApiPruebas(_cadenaSembrada, cadenaMongo);
        }
        finally
        {
            _candado.Release();
        }
    }

    public HttpClient CrearClienteAnonimo()
    {
        return CreateClient();
    }

    public Task<string> ObtenerTokenComoAsync(string nombreUsuario)
    {
        return _tokens.GetOrAdd(nombreUsuario, ObtenerTokenAsync);
    }

    public async Task<HttpClient> CrearClienteComoAsync(string nombreUsuario)
    {
        var token = await ObtenerTokenComoAsync(nombreUsuario);
        var cliente = CreateClient();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return cliente;
    }

    public string GenerarTokenExpirado(string nombreUsuario)
    {
        var ahora = DateTime.UtcNow;
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = Services.GetRequiredService<IOptions<OpcionesJwt>>().Value.Emisor,
            Audience = Services.GetRequiredService<IOptions<OpcionesJwt>>().Value.Audiencia,
            IssuedAt = ahora.AddHours(-3),
            NotBefore = ahora.AddHours(-3),
            Expires = ahora.AddHours(-2),
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = Guid.NewGuid().ToString(),
                [JwtRegisteredClaimNames.Name] = nombreUsuario,
                ["role"] = new[] { "Administrador" }
            },
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(CLAVE_JWT_PRUEBAS)),
                SecurityAlgorithms.HmacSha256)
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    private async Task<string> ObtenerTokenAsync(string nombreUsuario)
    {
        using var cliente = CreateClient();
        using var respuesta = await cliente.PostAsJsonAsync(
            "/api/v1/autenticacion/iniciar-sesion",
            new { nombreUsuario, contrasenia = CONTRASENIA_DEMO });
        respuesta.EnsureSuccessStatusCode();
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        return cuerpo.GetProperty("datos").GetProperty("token").GetString()!;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Pruebas");
        builder.UseSetting("ConnectionStrings:BaseDatos", cadenaConexion);
        builder.UseSetting("Jwt:Clave", CLAVE_JWT_PRUEBAS);
        builder.UseSetting("Cifrado:Clave", CLAVE_CIFRADO_PRUEBAS);
        if (cadenaMongo is not null)
        {
            builder.UseSetting("Mongo:CadenaConexion", cadenaMongo);
        }
        builder.ConfigureTestServices(servicios =>
        {
            servicios.AddMassTransitTestHarness(RegistroMensajeria.ConfigurarRegistro);
            servicios.Configure<TestHarnessOptions>(opciones =>
            {
                opciones.TestTimeout = TimeSpan.FromSeconds(60);
                opciones.TestInactivityTimeout = TimeSpan.FromSeconds(15);
            });
            if (cadenaMongo is null)
            {
                servicios.RemoveAll<IColaAuditoria>();
                servicios.AddSingleton<IColaAuditoria>(ColaAuditoria);
            }

            ConfigurarServicios?.Invoke(servicios);
        });
    }
}

public sealed class ColaAuditoriaCaptura : IColaAuditoria
{
    public ConcurrentQueue<RegistroAuditoria> Registros { get; } = new();

    public ConcurrentQueue<RegistroTraficoHttp> Trafico { get; } = new();

    public bool Encolar(RegistroAuditoria registro)
    {
        Registros.Enqueue(registro);
        return true;
    }

    public bool Encolar(RegistroTraficoHttp registro)
    {
        Trafico.Enqueue(registro);
        return true;
    }
}
