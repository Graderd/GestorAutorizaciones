using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.ARS;

public class Servicio : EntidadCatalogo
{
    public Guid IdTipoServicio { get; set; }
    public TipoServicio TipoServicio { get; set; } = null!;
}
