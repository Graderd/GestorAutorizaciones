using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Seguridad;

public class Permiso : EntidadCatalogo
{
    public Guid IdFuncion { get; set; }
    public Funcion Funcion { get; set; } = null!;
}
