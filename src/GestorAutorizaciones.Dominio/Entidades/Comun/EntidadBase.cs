namespace GestorAutorizaciones.Dominio.Entidades.Comun;

public abstract class EntidadBase<TId> : IEntidadAuditable
{
    public TId Id { get; set; } = default!;
    public string CreadoPor { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public string? UltimaActualizacionPor { get; set; }
    public DateTime? UltimaFechaActualizacion { get; set; }
    public bool Activo { get; set; } = true;
}
