using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Relaciones;

public class ContactoConfiguracion() : ConfiguracionEntidadBase<Contacto>("Contactos", "Relaciones")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Contacto> builder)
    {
        builder.HasOne(e => e.Persona)
            .WithMany()
            .HasForeignKey(e => e.IdPersona)
            .IsRequired(false)
            .HasConstraintName("FK_Contactos_Personas_IdPersona");
        builder.HasOne(e => e.Empresa)
            .WithMany()
            .HasForeignKey(e => e.IdEmpresa)
            .IsRequired(false)
            .HasConstraintName("FK_Contactos_Empresas_IdEmpresa");
        builder.HasIndex(e => e.IdPersona).IsUnique().HasFilter("[IdPersona] IS NOT NULL").HasDatabaseName("UQ_Contactos_IdPersona");
        builder.HasIndex(e => e.IdEmpresa).IsUnique().HasFilter("[IdEmpresa] IS NOT NULL").HasDatabaseName("UQ_Contactos_IdEmpresa");
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Contactos_Tipo",
            "([EsPersona] = 1 AND [IdPersona] IS NOT NULL AND [IdEmpresa] IS NULL) OR ([EsPersona] = 0 AND [IdEmpresa] IS NOT NULL AND [IdPersona] IS NULL)"));
    }
}
