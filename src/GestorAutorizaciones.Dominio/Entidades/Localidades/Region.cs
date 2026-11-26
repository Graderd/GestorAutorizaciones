using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Localidades;

public class Region : EntidadCatalogo
{
    public Guid IdPais { get; set; }
    public Pais Pais { get; set; } = null!;
}
