using System.Buffers.Text;
using System.Globalization;
using System.Text;

namespace GestorAutorizaciones.Aplicacion.Utilidades;

public static class CodificadorCursor
{
    private const char SEPARADOR = '|';

    public static string Codificar(DateTime fecha, Guid id)
    {
        var texto = string.Create(CultureInfo.InvariantCulture, $"{fecha:O}{SEPARADOR}{id}");
        return Base64Url.EncodeToString(Encoding.UTF8.GetBytes(texto));
    }

    public static bool IntentarDecodificar(string cursor, out DateTime fecha, out Guid id)
    {
        fecha = default;
        id = default;
        if (string.IsNullOrWhiteSpace(cursor) || !Base64Url.IsValid(cursor))
        {
            return false;
        }

        string texto;
        try
        {
            texto = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(cursor));
        }
        catch (FormatException)
        {
            return false;
        }

        var partes = texto.Split(SEPARADOR);
        return partes.Length == 2
            && DateTime.TryParseExact(partes[0], "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out fecha)
            && Guid.TryParse(partes[1], out id);
    }
}
