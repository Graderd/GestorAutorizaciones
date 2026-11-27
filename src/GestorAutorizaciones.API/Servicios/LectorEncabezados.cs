using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Excepciones;

namespace GestorAutorizaciones.API.Servicios;

public static class LectorEncabezados
{
    public const string IDEMPOTENCY_KEY = "Idempotency-Key";
    public const string IF_MATCH = "If-Match";
    private const string PREFIJO_DEBIL = "W/";
    private const char COMILLAS = '"';

    public static Guid ObtenerClaveIdempotencia(HttpRequest solicitud)
    {
        var valores = solicitud.Headers[IDEMPOTENCY_KEY];
        if (valores.Count != 1 || !Guid.TryParse(valores[0], out var clave) || clave == Guid.Empty)
        {
            throw Invalido(IDEMPOTENCY_KEY, MensajesValidacion.CLAVE_IDEMPOTENCIA_REQUERIDA);
        }

        return clave;
    }

    public static byte[] ObtenerVersion(HttpRequest solicitud)
    {
        var valores = solicitud.Headers[IF_MATCH];
        if (valores.Count != 1 || !IntentarLeerVersion(valores[0], out var version))
        {
            throw Invalido(IF_MATCH, MensajesValidacion.IF_MATCH_INVALIDO);
        }

        return version;
    }

    private static bool IntentarLeerVersion(string? valor, out byte[] version)
    {
        version = [];
        var texto = valor.AsSpan().Trim();
        if (texto.StartsWith(PREFIJO_DEBIL, StringComparison.Ordinal))
        {
            texto = texto[PREFIJO_DEBIL.Length..];
        }

        if (texto.Length < 3 || texto[0] != COMILLAS || texto[^1] != COMILLAS)
        {
            return false;
        }

        var base64 = texto[1..^1];
        var bufer = new byte[base64.Length];
        if (base64.Contains(COMILLAS) || !Convert.TryFromBase64Chars(base64, bufer, out var escritos) || escritos == 0)
        {
            return false;
        }

        version = bufer[..escritos];
        return true;
    }

    private static ExcepcionValidacion Invalido(string clave, string mensaje)
    {
        return new ExcepcionValidacion(new Dictionary<string, string[]> { [clave] = [mensaje] });
    }
}
