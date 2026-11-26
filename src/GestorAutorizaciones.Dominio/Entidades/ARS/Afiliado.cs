using GestorAutorizaciones.Dominio.Entidades.Comun;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;

namespace GestorAutorizaciones.Dominio.Entidades.ARS;

public class Afiliado : EntidadBase<Guid>
{
    public Guid IdTipoAfiliado { get; set; }
    public Guid IdPersona { get; set; }
    public Guid? IdTitular { get; set; }
    public Guid IdContratante { get; set; }
    public string NumeroAfiliado { get; set; } = string.Empty;
    public TipoAfiliado TipoAfiliado { get; set; } = null!;
    public Persona Persona { get; set; } = null!;
    public Afiliado? Titular { get; set; }
    public Contratante Contratante { get; set; } = null!;
}
