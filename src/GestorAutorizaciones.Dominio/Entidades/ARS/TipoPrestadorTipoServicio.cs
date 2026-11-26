using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.ARS;

public class TipoPrestadorTipoServicio : EntidadBase<Guid>
{
    public Guid IdTipoPrestador { get; set; }
    public Guid IdTipoServicio { get; set; }
    public TipoPrestador TipoPrestador { get; set; } = null!;
    public TipoServicio TipoServicio { get; set; } = null!;
}
