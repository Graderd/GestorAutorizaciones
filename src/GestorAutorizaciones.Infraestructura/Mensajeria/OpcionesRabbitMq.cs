namespace GestorAutorizaciones.Infraestructura.Mensajeria;

public class OpcionesRabbitMq
{
    public const string SECCION = "RabbitMq";

    public string Host { get; set; } = string.Empty;
    public string VirtualHost { get; set; } = "/";
    public string Usuario { get; set; } = string.Empty;
    public string Contrasenia { get; set; } = string.Empty;
}
