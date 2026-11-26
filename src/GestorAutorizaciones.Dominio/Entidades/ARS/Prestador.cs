using GestorAutorizaciones.Dominio.Entidades.Comun;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;

namespace GestorAutorizaciones.Dominio.Entidades.ARS;

public class Prestador : EntidadBase<Guid>
{
    public Guid IdContacto { get; set; }
    public string NumeroPrestador { get; set; } = string.Empty;
    public Guid IdTipoPrestador { get; set; }
    public Contacto Contacto { get; set; } = null!;
    public TipoPrestador TipoPrestador { get; set; } = null!;
}
