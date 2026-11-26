using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class PrestadorConfiguracion() : ConfiguracionEntidadBase<Prestador>("Prestadores", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Prestador> builder)
    {
        builder.Property(e => e.NumeroPrestador).HasColumnType("nvarchar(20)").IsRequired();
        builder.HasIndex(e => e.NumeroPrestador).IsUnique().HasDatabaseName("UQ_Prestadores_NumeroPrestador");
        builder.HasIndex(e => e.IdContacto).IsUnique().HasDatabaseName("UQ_Prestadores_IdContacto");
        builder.HasOne(e => e.Contacto)
            .WithMany()
            .HasForeignKey(e => e.IdContacto)
            .HasConstraintName("FK_Prestadores_Contactos_IdContacto");
        builder.HasOne(e => e.TipoPrestador)
            .WithMany()
            .HasForeignKey(e => e.IdTipoPrestador)
            .HasConstraintName("FK_Prestadores_TiposPrestadores_IdTipoPrestador");
    }
}
