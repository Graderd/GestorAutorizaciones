using GestorAutorizaciones.Dominio.Enumerables;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GestorAutorizaciones.Dominio.Entidades.Auditoria;

public class RegistroAuditoria
{
    public ObjectId Id { get; set; }
    public string IdUsuario { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.String)]
    public TipoAuditoria Tipo { get; set; }

    public string NombreTabla { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public string? ValoresViejos { get; set; }
    public string? ValoresNuevos { get; set; }
    public string? ValoresConsultados { get; set; }
    public List<string>? ColumnasAfectadas { get; set; }
    public string PrimaryKey { get; set; } = string.Empty;
}
