using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class ContratanteConfiguracion() : ConfiguracionEntidadBase<Contratante>("Contratantes", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Contratante> builder)
    {
        builder.Property(e => e.NumeroContratante).HasColumnType("nvarchar(20)").IsRequired();
        builder.HasIndex(e => e.NumeroContratante).IsUnique().HasDatabaseName("UQ_Contratantes_NumeroContratante");
        builder.HasIndex(e => e.IdContacto).IsUnique().HasDatabaseName("UQ_Contratantes_IdContacto");
        builder.HasOne(e => e.Contacto)
            .WithMany()
            .HasForeignKey(e => e.IdContacto)
            .HasConstraintName("FK_Contratantes_Contactos_IdContacto");
    }
}
