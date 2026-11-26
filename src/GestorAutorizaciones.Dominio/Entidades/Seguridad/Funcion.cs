using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Seguridad;

public class Funcion : EntidadCatalogo
{
    public Guid IdOpcion { get; set; }
    public Opcion Opcion { get; set; } = null!;
}
