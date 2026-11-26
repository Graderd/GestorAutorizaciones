using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Relaciones;

public class Empresa : EntidadBase<Guid>
{
    public string Nombre { get; set; } = string.Empty;
    public string RNC { get; set; } = string.Empty;
    public DateOnly FechaConstitucion { get; set; }
}
