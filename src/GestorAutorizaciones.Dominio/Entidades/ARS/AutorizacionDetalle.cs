using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.ARS;

public class AutorizacionDetalle : EntidadBase<Guid>
{
    public Guid IdAutorizacion { get; set; }
    public Guid IdServicio { get; set; }
    public decimal MontoReclamado { get; set; }
    public decimal PorcentajeCobertura { get; set; }
    public decimal MontoArs { get; set; }
    public decimal MontoAfiliado { get; set; }
    public Autorizacion Autorizacion { get; set; } = null!;
    public Servicio Servicio { get; set; } = null!;
}
