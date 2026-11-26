using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Entidades.Comun;
using GestorAutorizaciones.Dominio.Excepciones;

namespace GestorAutorizaciones.Dominio.Entidades.ARS;

public class Autorizacion : EntidadBase<Guid>
{
    public string NumeroAutorizacion { get; set; } = string.Empty;
    public Guid IdAfiliado { get; set; }
    public Guid IdPrestador { get; set; }
    public Guid IdIntermediario { get; set; }
    public Guid IdContratante { get; set; }
    public DateTime FechaAutorizacion { get; set; }
    public decimal MontoReclamadoTotal { get; set; }
    public decimal MontoArsTotal { get; set; }
    public decimal MontoAfiliadoTotal { get; set; }
    public Guid ClaveIdempotencia { get; set; }
    public string HashSolicitud { get; set; } = string.Empty;
    public byte[] VersionFila { get; set; } = [];
    public string? MotivoInactivacion { get; set; }
    public DateTime? FechaInactivacion { get; set; }
    public Afiliado Afiliado { get; set; } = null!;
    public Prestador Prestador { get; set; } = null!;
    public Intermediario Intermediario { get; set; } = null!;
    public Contratante Contratante { get; set; } = null!;
    public ICollection<AutorizacionDetalle> Detalles { get; set; } = [];

    public void ReemplazarDetalles(IEnumerable<(Guid IdServicio, DistribucionMonto Distribucion)> detalles)
    {
        var nuevos = detalles
            .Select(d => new AutorizacionDetalle
            {
                IdAutorizacion = Id,
                IdServicio = d.IdServicio,
                MontoReclamado = d.Distribucion.MontoReclamado,
                PorcentajeCobertura = d.Distribucion.PorcentajeArs,
                MontoArs = d.Distribucion.MontoArs,
                MontoAfiliado = d.Distribucion.MontoAfiliado
            })
            .ToList();

        if (nuevos.Count == 0)
        {
            throw new ExcepcionValidacion(MensajesValidacion.AUTORIZACION_SIN_DETALLES);
        }

        Detalles.Clear();
        foreach (var detalle in nuevos)
        {
            Detalles.Add(detalle);
        }

        MontoReclamadoTotal = nuevos.Sum(d => d.MontoReclamado);
        MontoArsTotal = nuevos.Sum(d => d.MontoArs);
        MontoAfiliadoTotal = nuevos.Sum(d => d.MontoAfiliado);
    }

    public void CambiarParticipantes(Guid idPrestador, Guid idIntermediario)
    {
        IdPrestador = idPrestador;
        IdIntermediario = idIntermediario;
    }

    public void Inactivar(string motivo, DateTime fechaUtc)
    {
        if (!Activo)
        {
            throw new ExcepcionConflicto(MensajesValidacion.AUTORIZACION_YA_INACTIVA);
        }

        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new ExcepcionValidacion(MensajesValidacion.MOTIVO_INACTIVACION_REQUERIDO);
        }

        Activo = false;
        MotivoInactivacion = motivo;
        FechaInactivacion = fechaUtc;
    }

    public void AsegurarEditable()
    {
        if (!Activo)
        {
            throw new ExcepcionConflicto(MensajesValidacion.AUTORIZACION_INACTIVA_NO_EDITABLE);
        }
    }
}
