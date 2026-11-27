using MongoDB.Bson;

namespace GestorAutorizaciones.Dominio.Entidades.Auditoria;

public class RegistroTraficoHttp
{
    public ObjectId Id { get; set; }
    public string? IdUsuario { get; set; }
    public string? NombreUsuario { get; set; }
    public string? DireccionIP { get; set; }
    public string Metodo { get; set; } = string.Empty;
    public string Ruta { get; set; } = string.Empty;
    public string? QueryString { get; set; }
    public string? RequestBody { get; set; }
    public string? ResponseBody { get; set; }
    public int CodigoHttp { get; set; }
    public long DuracionMs { get; set; }
    public string? AgenteUsuario { get; set; }
    public DateTime Timestamp { get; set; }
}
