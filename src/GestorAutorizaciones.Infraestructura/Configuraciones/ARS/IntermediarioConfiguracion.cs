using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class IntermediarioConfiguracion() : ConfiguracionEntidadBase<Intermediario>("Intermediarios", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Intermediario> builder)
    {
        builder.Property(e => e.NumeroIntermediario).HasColumnType("nvarchar(20)").IsRequired();
        builder.HasIndex(e => e.NumeroIntermediario).IsUnique().HasDatabaseName("UQ_Intermediarios_NumeroIntermediario");
        builder.HasIndex(e => e.IdContacto).IsUnique().HasDatabaseName("UQ_Intermediarios_IdContacto");
        builder.HasOne(e => e.Contacto)
            .WithMany()
            .HasForeignKey(e => e.IdContacto)
            .HasConstraintName("FK_Intermediarios_Contactos_IdContacto");
    }
}
