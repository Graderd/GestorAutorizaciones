namespace GestorAutorizaciones.Infraestructura.Seguridad;

public class OpcionesCifrado
{
    public const string SECCION = "Cifrado";
    public const int LONGITUD_CLAVE_BYTES = 32;
    public const string ENTORNO_PRUEBAS = "Pruebas";

    public string Clave { get; set; } = string.Empty;

    public static bool TryLeerClave(string? clave, out byte[] bytes)
    {
        bytes = new byte[LONGITUD_CLAVE_BYTES];
        if (string.IsNullOrWhiteSpace(clave))
        {
            return false;
        }

        return Convert.TryFromBase64String(clave, bytes, out var escritos) && escritos == LONGITUD_CLAVE_BYTES;
    }
}
