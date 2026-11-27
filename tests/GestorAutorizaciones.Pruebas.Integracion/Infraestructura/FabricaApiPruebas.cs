extern alias API;

using System.Collections.Concurrent;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Seeders;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;

namespace GestorAutorizaciones.Pruebas.Integracion.Infraestructura;

public sealed class FabricaApiPruebas(string cadenaConexion, bool usarJwtReal = false) : WebApplicationFactory<API::Program>
{
    private const decimal ESCALA = 0.001m;
    private static readonly SemaphoreSlim _candado = new(1, 1);
    private static string? _cadenaSembrada;

    public string CadenaConexion => cadenaConexion;

    public PublicadorEventosCaptura Publicador { get; } = new();

    public const string CLAVE_JWT_PRUEBAS = "clave-jwt-solo-para-pruebas-0123456789-abcdef";

    public static async Task<FabricaApiPruebas> CrearAsync(ContenedorSqlFixture fixture, bool usarJwtReal = false)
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

            return new FabricaApiPruebas(_cadenaSembrada, usarJwtReal);
        }
        finally
        {
            _candado.Release();
        }
    }

    public HttpClient CrearCliente(string? rol = "Administrador")
    {
        var cliente = CreateClient();
        if (rol is not null)
        {
            cliente.DefaultRequestHeaders.Add(ManejadorAutenticacionPruebas.ENCABEZADO, rol);
        }

        return cliente;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Pruebas");
        builder.UseSetting("ConnectionStrings:BaseDatos", cadenaConexion);
        builder.UseSetting("Jwt:Clave", CLAVE_JWT_PRUEBAS);
        builder.ConfigureTestServices(servicios =>
        {
            if (!usarJwtReal)
            {
                servicios.AddAuthentication(ManejadorAutenticacionPruebas.ESQUEMA)
                    .AddScheme<AuthenticationSchemeOptions, ManejadorAutenticacionPruebas>(ManejadorAutenticacionPruebas.ESQUEMA, _ => { });
            }

            servicios.RemoveAll<IPublicadorEventos>();
            servicios.AddSingleton<IPublicadorEventos>(Publicador);
        });
    }
}

public sealed class PublicadorEventosCaptura : IPublicadorEventos
{
    public ConcurrentQueue<object> Eventos { get; } = new();

    public Task PublicarAsync<T>(T evento, CancellationToken cancelacion) where T : class
    {
        Eventos.Enqueue(evento);
        return Task.CompletedTask;
    }
}

