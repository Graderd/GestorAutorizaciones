using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GestorAutorizaciones.Pruebas.Integracion.Infraestructura;

public class ManejadorAutenticacionPruebas(
    IOptionsMonitor<AuthenticationSchemeOptions> opciones,
    ILoggerFactory registrador,
    UrlEncoder codificador) : AuthenticationHandler<AuthenticationSchemeOptions>(opciones, registrador, codificador)
{
    public const string ESQUEMA = "Pruebas";
    public const string ENCABEZADO = "X-Usuario-Prueba";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(ENCABEZADO, out var valor) || string.IsNullOrWhiteSpace(valor))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var rol = valor.ToString();
        var identidad = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, $"prueba.{rol.ToLowerInvariant()}"),
                new Claim(ClaimTypes.Role, rol)
            ],
            ESQUEMA);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identidad), ESQUEMA);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
