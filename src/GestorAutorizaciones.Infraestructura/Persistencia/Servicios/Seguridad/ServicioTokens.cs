using System.Text;
using GestorAutorizaciones.Aplicacion.DTOS.Seguridad;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Seguridad;
using GestorAutorizaciones.Infraestructura.Seguridad;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Seguridad;

public class ServicioTokens(IOptions<OpcionesJwt> opciones, TimeProvider proveedorTiempo) : IServicioTokens
{
    public const string CLAIM_ROL = "role";

    private readonly JsonWebTokenHandler _manejador = new();

    public TokenDto Generar(Guid idUsuario, string nombreUsuario, IEnumerable<string> roles)
    {
        var configuracion = opciones.Value;
        var ahora = proveedorTiempo.GetUtcNow().UtcDateTime;
        var expiracion = ahora.AddMinutes(configuracion.MinutosExpiracion);
        var claims = new Dictionary<string, object>
        {
            [JwtRegisteredClaimNames.Sub] = idUsuario.ToString(),
            [JwtRegisteredClaimNames.Name] = nombreUsuario,
            [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString(),
            [CLAIM_ROL] = roles.ToArray()
        };
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = configuracion.Emisor,
            Audience = configuracion.Audiencia,
            IssuedAt = ahora,
            NotBefore = ahora,
            Expires = expiracion,
            Claims = claims,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuracion.Clave)),
                SecurityAlgorithms.HmacSha256)
        };

        return new TokenDto(_manejador.CreateToken(descriptor), expiracion);
    }
}
