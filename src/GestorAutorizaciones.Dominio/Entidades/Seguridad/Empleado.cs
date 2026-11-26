using GestorAutorizaciones.Dominio.Entidades.Comun;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;

namespace GestorAutorizaciones.Dominio.Entidades.Seguridad;

public class Empleado : EntidadBase<Guid>
{
    public string Codigo { get; set; } = string.Empty;
    public Guid IdContacto { get; set; }
    public DateOnly FechaIngreso { get; set; }
    public Contacto Contacto { get; set; } = null!;
}
