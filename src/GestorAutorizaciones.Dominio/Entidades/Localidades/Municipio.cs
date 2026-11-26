using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Localidades;

public class Municipio : EntidadCatalogo
{
    public Guid IdProvincia { get; set; }
    public Provincia Provincia { get; set; } = null!;
}
