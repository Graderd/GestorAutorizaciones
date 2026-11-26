using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class AutorizacionDetalleConfiguracion() : ConfiguracionEntidadBase<AutorizacionDetalle>("AutorizacionesDetalle", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<AutorizacionDetalle> builder)
    {
        builder.Property(e => e.MontoReclamado).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(e => e.PorcentajeCobertura).HasColumnType("decimal(5,2)").IsRequired();
        builder.Property(e => e.MontoArs).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(e => e.MontoAfiliado).HasColumnType("decimal(18,2)").IsRequired();
        builder.HasOne(e => e.Autorizacion)
            .WithMany(a => a.Detalles)
            .HasForeignKey(e => e.IdAutorizacion)
            .HasConstraintName("FK_AutorizacionesDetalle_Autorizaciones_IdAutorizacion")
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Servicio)
            .WithMany()
            .HasForeignKey(e => e.IdServicio)
            .HasConstraintName("FK_AutorizacionesDetalle_Servicios_IdServicio");
        builder.HasIndex(e => new { e.IdAutorizacion, e.IdServicio }).IsUnique().HasDatabaseName("UQ_AutorizacionesDetalle_Autorizacion_Servicio");
        builder.HasIndex(e => new { e.IdServicio, e.IdAutorizacion })
            .HasDatabaseName("IX_AutorizacionesDetalle_Servicio_Autorizacion")
            .IncludeProperties(e => new { e.MontoReclamado, e.PorcentajeCobertura, e.MontoArs, e.MontoAfiliado });
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_AutorizacionesDetalle_Montos",
            "[MontoReclamado] > 0 AND [MontoArs] >= 0 AND [MontoAfiliado] >= 0 AND [PorcentajeCobertura] >= 0 AND [PorcentajeCobertura] <= 100 AND [MontoArs] + [MontoAfiliado] = [MontoReclamado]"));
    }
}
