using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class TipoPrestadorTipoServicioConfiguracion() : ConfiguracionEntidadBase<TipoPrestadorTipoServicio>("TiposPrestadoresTiposServicios", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<TipoPrestadorTipoServicio> builder)
    {
        builder.HasOne(e => e.TipoPrestador)
            .WithMany()
            .HasForeignKey(e => e.IdTipoPrestador)
            .HasConstraintName("FK_TiposPrestadoresTiposServicios_TiposPrestadores_IdTipoPrestador");
        builder.HasOne(e => e.TipoServicio)
            .WithMany()
            .HasForeignKey(e => e.IdTipoServicio)
            .HasConstraintName("FK_TiposPrestadoresTiposServicios_TiposServicios_IdTipoServicio");
        builder.HasIndex(e => new { e.IdTipoPrestador, e.IdTipoServicio }).IsUnique().HasDatabaseName("UQ_TiposPrestadoresTiposServicios_Par");
    }
}
