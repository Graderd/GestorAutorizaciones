using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Localidades;

public class Barrio : EntidadCatalogo
{
    public Guid IdSeccion { get; set; }
    public Seccion Seccion { get; set; } = null!;
}
