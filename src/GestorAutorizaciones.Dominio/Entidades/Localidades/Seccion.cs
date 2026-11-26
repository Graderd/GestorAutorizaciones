using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Localidades;

public class Seccion : EntidadCatalogo
{
    public Guid IdDistrito { get; set; }
    public Distrito Distrito { get; set; } = null!;
}
