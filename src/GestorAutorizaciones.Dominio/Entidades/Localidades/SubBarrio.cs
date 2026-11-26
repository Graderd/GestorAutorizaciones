using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Localidades;

public class SubBarrio : EntidadCatalogo
{
    public Guid IdBarrio { get; set; }
    public Barrio Barrio { get; set; } = null!;
}
