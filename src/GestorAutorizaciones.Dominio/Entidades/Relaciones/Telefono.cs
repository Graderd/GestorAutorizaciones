using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Relaciones;

public class Telefono : EntidadBase<Guid>
{
    public Guid IdTipoTelefono { get; set; }
    public Guid? IdContacto { get; set; }
    public Guid? IdAfiliado { get; set; }
    public string NumeroTelefono { get; set; } = string.Empty;
    public bool Predeterminado { get; set; }
    public TipoTelefono TipoTelefono { get; set; } = null!;
}
