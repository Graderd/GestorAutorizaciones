namespace GestorAutorizaciones.Dominio.Entidades.Comun;

public interface IEntidadAuditable
{
    string CreadoPor { get; set; }
    DateTime FechaCreacion { get; set; }
    string? UltimaActualizacionPor { get; set; }
    DateTime? UltimaFechaActualizacion { get; set; }
    bool Activo { get; set; }
}
