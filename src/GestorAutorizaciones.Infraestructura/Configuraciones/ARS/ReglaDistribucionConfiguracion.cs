using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class ReglaDistribucionConfiguracion() : ConfiguracionEntidadBase<ReglaDistribucion>("ReglasDistribucion", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<ReglaDistribucion> builder)
    {
        builder.Property(e => e.PorcentajeArs).HasColumnType("decimal(5,2)").IsRequired();
        builder.Property(e => e.VigenteDesde).HasColumnType("datetime2").IsRequired();
        builder.Property(e => e.VigenteHasta).HasColumnType("datetime2");
        builder.HasOne<TipoServicio>()
            .WithMany()
            .HasForeignKey(e => e.IdTipoServicio)
            .IsRequired(false)
            .HasConstraintName("FK_ReglasDistribucion_TiposServicios_IdTipoServicio");
        builder.ToTable(t => t.HasCheckConstraint("CK_ReglasDistribucion_Porcentaje", "[PorcentajeArs] >= 0 AND [PorcentajeArs] <= 100"));
    }
}
