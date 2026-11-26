using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class AfiliadoConfiguracion() : ConfiguracionEntidadBase<Afiliado>("Afiliados", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Afiliado> builder)
    {
        builder.Property(e => e.NumeroAfiliado).HasColumnType("nvarchar(20)").IsRequired();
        builder.HasIndex(e => e.NumeroAfiliado).IsUnique().HasDatabaseName("UQ_Afiliados_NumeroAfiliado");
        builder.HasIndex(e => e.IdPersona).IsUnique().HasDatabaseName("UQ_Afiliados_IdPersona");
        builder.HasOne(e => e.TipoAfiliado)
            .WithMany()
            .HasForeignKey(e => e.IdTipoAfiliado)
            .HasConstraintName("FK_Afiliados_TipoAfiliados_IdTipoAfiliado");
        builder.HasOne(e => e.Persona)
            .WithMany()
            .HasForeignKey(e => e.IdPersona)
            .HasConstraintName("FK_Afiliados_Personas_IdPersona");
        builder.HasOne(e => e.Titular)
            .WithMany()
            .HasForeignKey(e => e.IdTitular)
            .IsRequired(false)
            .HasConstraintName("FK_Afiliados_Afiliados_IdTitular");
        builder.HasOne(e => e.Contratante)
            .WithMany()
            .HasForeignKey(e => e.IdContratante)
            .HasConstraintName("FK_Afiliados_Contratantes_IdContratante");
        builder.ToTable(t => t.HasCheckConstraint("CK_Afiliados_TitularDistinto", "[IdTitular] IS NULL OR [IdTitular] <> [Id]"));
    }
}
