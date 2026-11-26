using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Entidades.Comun;
using GestorAutorizaciones.Dominio.Excepciones;

namespace GestorAutorizaciones.Dominio.Entidades.ARS;

public class ReglaDistribucion : EntidadBase<Guid>
{
    public decimal PorcentajeArs { get; set; }
    public Guid? IdTipoServicio { get; set; }
    public DateTime VigenteDesde { get; set; }
    public DateTime? VigenteHasta { get; set; }

    public DistribucionMonto Calcular(decimal montoReclamado)
    {
        if (montoReclamado < 0)
        {
            throw new ExcepcionValidacion(MensajesValidacion.MONTO_NEGATIVO);
        }

        var montoArs = Math.Round(montoReclamado * PorcentajeArs / 100m, 2, MidpointRounding.AwayFromZero);
        return new DistribucionMonto(montoReclamado, PorcentajeArs, montoArs, montoReclamado - montoArs);
    }

    public bool EstaVigenteEn(DateTime fechaUtc)
    {
        return fechaUtc >= VigenteDesde && (VigenteHasta is null || fechaUtc < VigenteHasta);
    }
}
