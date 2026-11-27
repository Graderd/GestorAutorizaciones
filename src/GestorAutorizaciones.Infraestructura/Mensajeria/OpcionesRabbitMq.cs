namespace GestorAutorizaciones.Infraestructura.Mensajeria;

public sealed class OpcionesRabbitMq
{
    public const string SECCION = "RabbitMq";
    public const string ENTORNO_PRUEBAS = "Pruebas";

    public string Host { get; set; } = string.Empty;
    public string VirtualHost { get; set; } = "/";
    public string Usuario { get; set; } = string.Empty;
    public string Contrasenia { get; set; } = string.Empty;
}
