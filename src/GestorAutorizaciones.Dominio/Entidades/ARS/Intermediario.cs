using GestorAutorizaciones.Dominio.Entidades.Comun;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;

namespace GestorAutorizaciones.Dominio.Entidades.ARS;

public class Intermediario : EntidadBase<Guid>
{
    public Guid IdContacto { get; set; }
    public string NumeroIntermediario { get; set; } = string.Empty;
    public Contacto Contacto { get; set; } = null!;
}
