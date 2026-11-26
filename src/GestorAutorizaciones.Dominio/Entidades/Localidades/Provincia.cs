using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Localidades;

public class Provincia : EntidadCatalogo
{
    public Guid IdPais { get; set; }
    public Guid? IdRegion { get; set; }
    public Pais Pais { get; set; } = null!;
    public Region? Region { get; set; }
}
