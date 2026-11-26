using GestorAutorizaciones.Dominio.Entidades.Comun;
using Microsoft.AspNetCore.Identity;

namespace GestorAutorizaciones.Dominio.Entidades.Seguridad;

public class Rol : IdentityRole<Guid>, IEntidadAuditable
{
    public string CreadoPor { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public string? UltimaActualizacionPor { get; set; }
    public DateTime? UltimaFechaActualizacion { get; set; }
    public bool Activo { get; set; } = true;
}
