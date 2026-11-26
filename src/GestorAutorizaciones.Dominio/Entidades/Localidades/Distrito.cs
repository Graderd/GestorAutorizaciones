using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Localidades;

public class Distrito : EntidadCatalogo
{
    public Guid IdMunicipio { get; set; }
    public Municipio Municipio { get; set; } = null!;
}
