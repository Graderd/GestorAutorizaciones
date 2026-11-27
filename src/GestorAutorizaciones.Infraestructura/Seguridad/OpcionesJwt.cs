namespace GestorAutorizaciones.Infraestructura.Seguridad;

public class OpcionesJwt
{
    public const string SECCION = "Jwt";
    public const int LONGITUD_MINIMA_CLAVE_BYTES = 32;

    public string Emisor { get; set; } = string.Empty;
    public string Audiencia { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public int MinutosExpiracion { get; set; } = 60;
}
