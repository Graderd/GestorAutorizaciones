using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Relaciones;

public class Direccion : EntidadBase<Guid>
{
    public Guid IdTipoDireccion { get; set; }
    public Guid? IdContacto { get; set; }
    public Guid? IdAfiliado { get; set; }
    public string Calle { get; set; } = string.Empty;
    public string NumeroCalle { get; set; } = "1";
    public string? NumeroCasaApartamento { get; set; }
    public string? Referencia { get; set; }
    public Guid? IdSubBarrio { get; set; }
    public Guid IdBarrio { get; set; }
    public bool Predeterminada { get; set; }
    public TipoDireccion TipoDireccion { get; set; } = null!;
}
