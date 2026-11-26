using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Seguridad;

public class EmpleadoUsuario : EntidadBase<Guid>
{
    public Guid IdUsuario { get; set; }
    public Guid IdEmpleado { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public Empleado Empleado { get; set; } = null!;
}
