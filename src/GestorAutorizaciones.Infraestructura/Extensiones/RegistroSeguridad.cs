using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Infraestructura.Hubs;
using GestorAutorizaciones.Infraestructura.Interceptores;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Seguridad;
using GestorAutorizaciones.Infraestructura.Seguridad;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroSeguridad
{
    public const string POLITICA_INICIO_SESION = "inicio-sesion";
    private const int SOLICITUDES_INICIO_SESION_POR_MINUTO = 10;
    private const string SECCION_PROXIES = "ProxiesConfiables";
    private const string CLIENTE_DESCONOCIDO = "desconocido";
    private const string PARAMETRO_TOKEN_QUERY = "access_token";

    public static IServiceCollection AgregarSeguridad(this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<OpcionesJwt>()
            .Bind(configuracion.GetSection(OpcionesJwt.SECCION))
            .Validate(
                opciones => !string.IsNullOrWhiteSpace(opciones.Clave) && Encoding.UTF8.GetByteCount(opciones.Clave) >= OpcionesJwt.LONGITUD_MINIMA_CLAVE_BYTES,
                $"La clave Jwt debe tener al menos {OpcionesJwt.LONGITUD_MINIMA_CLAVE_BYTES} bytes.")
            .Validate(opciones => !string.IsNullOrWhiteSpace(opciones.Emisor), "El emisor Jwt es requerido.")
            .Validate(opciones => !string.IsNullOrWhiteSpace(opciones.Audiencia), "La audiencia Jwt es requerida.")
            .Validate(opciones => opciones.MinutosExpiracion > 0, "Los minutos de expiracion Jwt deben ser mayores que cero.")
            .ValidateOnStart();

        servicios.AddIdentityCore<Usuario>(opciones =>
            {
                opciones.User.RequireUniqueEmail = false;
                opciones.Lockout.MaxFailedAccessAttempts = 5;
                opciones.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                opciones.Lockout.AllowedForNewUsers = true;
            })
            .AddRoles<Rol>()
            .AddEntityFrameworkStores<ContextoAplicacion>()
            .AddSignInManager();

        servicios.AgregarProxiesConfiables(configuracion);
        servicios.AddScoped<IServicioTokens, ServicioTokens>();
        servicios.AddScoped<IServicioInicioSesion, ServicioInicioSesion>();
        servicios.AddScoped<IServicioPermisos, ServicioPermisos>();
        servicios.AddAuthorization(opciones =>
            opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        servicios.AddSingleton<IAuthorizationPolicyProvider, ProveedorPoliticasPermisos>();
        servicios.AddScoped<IAuthorizationHandler, ManejadorPermisos>();

        servicios.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        servicios.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<OpcionesJwt>>((opciones, jwt) =>
            {
                var configuracionJwt = jwt.Value;
                opciones.MapInboundClaims = true;
                foreach (var manejador in opciones.TokenHandlers.OfType<JsonWebTokenHandler>())
                {
                    manejador.InboundClaimTypeMap[JwtRegisteredClaimNames.Name] = ClaimTypes.Name;
                }

                opciones.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuracionJwt.Emisor,
                    ValidateAudience = true,
                    ValidAudience = configuracionJwt.Audiencia,
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuracionJwt.Clave)),
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };
                opciones.Events ??= new JwtBearerEvents();
                var recibirMensajeAnterior = opciones.Events.OnMessageReceived;
                opciones.Events.OnMessageReceived = async contexto =>
                {
                    await recibirMensajeAnterior(contexto);
                    if (string.IsNullOrEmpty(contexto.Token)
                        && contexto.Request.Path.StartsWithSegments(HubAutorizaciones.RUTA, StringComparison.OrdinalIgnoreCase)
                        && contexto.Request.Query.TryGetValue(PARAMETRO_TOKEN_QUERY, out var token)
                        && !string.IsNullOrWhiteSpace(token))
                    {
                        contexto.Token = token.ToString();
                    }
                };
            });

        servicios.AddRateLimiter(opciones =>
        {
            opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            opciones.AddPolicy(POLITICA_INICIO_SESION, contexto => RateLimitPartition.GetFixedWindowLimiter(
                contexto.Connection.RemoteIpAddress?.ToString() ?? CLIENTE_DESCONOCIDO,
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = SOLICITUDES_INICIO_SESION_POR_MINUTO,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));
            opciones.OnRejected = async (contexto, cancelacion) =>
            {
                contexto.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                if (contexto.Lease.TryGetMetadata(MetadataName.RetryAfter, out var reintentarEn))
                {
                    contexto.HttpContext.Response.Headers.RetryAfter =
                        Math.Max(1, (int)Math.Ceiling(reintentarEn.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                await contexto.HttpContext.Response.WriteAsJsonAsync(
                    ConstructorRespuestasError.Crear(contexto.HttpContext, StatusCodes.Status429TooManyRequests, MensajesValidacion.DEMASIADAS_SOLICITUDES),
                    cancelacion);
            };
        });

        return servicios;
    }

    private static void AgregarProxiesConfiables(this IServiceCollection servicios, IConfiguration configuracion)
    {
        var seccion = configuracion.GetSection(SECCION_PROXIES);
        var proxies = seccion.GetSection("Proxies").Get<string[]>() ?? [];
        var redes = seccion.GetSection("Redes").Get<string[]>() ?? [];
        servicios.Configure<ForwardedHeadersOptions>(opciones =>
        {
            opciones.ForwardedHeaders = proxies.Length + redes.Length > 0
                ? ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
                : ForwardedHeaders.None;
            opciones.KnownProxies.Clear();
            opciones.KnownIPNetworks.Clear();
            foreach (var proxy in proxies)
            {
                opciones.KnownProxies.Add(IPAddress.Parse(proxy));
            }

            foreach (var red in redes)
            {
                opciones.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(red));
            }
        });
    }
}
