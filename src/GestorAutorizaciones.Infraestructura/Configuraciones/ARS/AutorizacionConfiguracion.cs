using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class AutorizacionConfiguracion() : ConfiguracionEntidadBase<Autorizacion>("Autorizaciones", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Autorizacion> builder)
    {
        builder.Property(e => e.NumeroAutorizacion).HasColumnType("nvarchar(20)").IsRequired();
        builder.HasIndex(e => e.NumeroAutorizacion).IsUnique().HasDatabaseName("UQ_Autorizaciones_NumeroAutorizacion");
        builder.HasIndex(e => e.ClaveIdempotencia).IsUnique().HasDatabaseName("UQ_Autorizaciones_ClaveIdempotencia");
        builder.Property(e => e.HashSolicitud).HasColumnType("char(64)").IsRequired();
        builder.Property(e => e.VersionFila).IsRowVersion();
        builder.Property(e => e.MotivoInactivacion).HasColumnType("nvarchar(500)");
        builder.Property(e => e.FechaAutorizacion).HasColumnType("datetime2").IsRequired();
        builder.Property(e => e.FechaInactivacion).HasColumnType("datetime2");
        builder.Property(e => e.MontoReclamadoTotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(e => e.MontoArsTotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(e => e.MontoAfiliadoTotal).HasColumnType("decimal(18,2)").IsRequired();
        builder.HasOne(e => e.Afiliado)
            .WithMany()
            .HasForeignKey(e => e.IdAfiliado)
            .HasConstraintName("FK_Autorizaciones_Afiliados_IdAfiliado");
        builder.HasOne(e => e.Prestador)
            .WithMany()
            .HasForeignKey(e => e.IdPrestador)
            .HasConstraintName("FK_Autorizaciones_Prestadores_IdPrestador");
        builder.HasOne(e => e.Intermediario)
            .WithMany()
            .HasForeignKey(e => e.IdIntermediario)
            .HasConstraintName("FK_Autorizaciones_Intermediarios_IdIntermediario");
        builder.HasOne(e => e.Contratante)
            .WithMany()
            .HasForeignKey(e => e.IdContratante)
            .HasConstraintName("FK_Autorizaciones_Contratantes_IdContratante");
        builder.HasIndex(e => new { e.FechaAutorizacion, e.Id })
            .IsDescending(true, true)
            .HasDatabaseName("IX_Autorizaciones_FechaAutorizacion")
            .IncludeProperties(e => new
            {
                e.NumeroAutorizacion,
                e.IdAfiliado,
                e.IdPrestador,
                e.IdIntermediario,
                e.IdContratante,
                e.MontoReclamadoTotal,
                e.MontoArsTotal,
                e.MontoAfiliadoTotal,
                e.Activo
            });
        builder.HasIndex(e => new { e.IdAfiliado, e.FechaAutorizacion, e.Id })
            .IsDescending(false, true, true)
            .HasDatabaseName("IX_Autorizaciones_IdAfiliado_FechaAutorizacion")
            .IncludeProperties(e => new
            {
                e.NumeroAutorizacion,
                e.IdPrestador,
                e.IdIntermediario,
                e.IdContratante,
                e.MontoReclamadoTotal,
                e.MontoArsTotal,
                e.MontoAfiliadoTotal,
                e.Activo
            });
        builder.HasIndex(e => new { e.IdPrestador, e.FechaAutorizacion, e.Id })
            .IsDescending(false, true, true)
            .HasDatabaseName("IX_Autorizaciones_IdPrestador_FechaAutorizacion")
            .IncludeProperties(e => new
            {
                e.NumeroAutorizacion,
                e.IdAfiliado,
                e.IdIntermediario,
                e.IdContratante,
                e.MontoReclamadoTotal,
                e.MontoArsTotal,
                e.MontoAfiliadoTotal,
                e.Activo
            });
        builder.HasIndex(e => new { e.IdIntermediario, e.FechaAutorizacion, e.Id })
            .IsDescending(false, true, true)
            .HasDatabaseName("IX_Autorizaciones_IdIntermediario_FechaAutorizacion")
            .IncludeProperties(e => new
            {
                e.NumeroAutorizacion,
                e.IdAfiliado,
                e.IdPrestador,
                e.IdContratante,
                e.MontoReclamadoTotal,
                e.MontoArsTotal,
                e.MontoAfiliadoTotal,
                e.Activo
            });
        builder.HasIndex(e => new { e.IdContratante, e.FechaAutorizacion, e.Id })
            .IsDescending(false, true, true)
            .HasDatabaseName("IX_Autorizaciones_IdContratante_FechaAutorizacion")
            .IncludeProperties(e => new
            {
                e.NumeroAutorizacion,
                e.IdAfiliado,
                e.IdPrestador,
                e.IdIntermediario,
                e.MontoReclamadoTotal,
                e.MontoArsTotal,
                e.MontoAfiliadoTotal,
                e.Activo
            });
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Autorizaciones_Totales",
            "[MontoReclamadoTotal] >= 0 AND [MontoArsTotal] >= 0 AND [MontoAfiliadoTotal] >= 0 AND [MontoArsTotal] + [MontoAfiliadoTotal] = [MontoReclamadoTotal]"));
    }
}
