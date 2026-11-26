using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Relaciones;

public class TelefonoConfiguracion() : ConfiguracionEntidadBase<Telefono>("Telefonos", "Relaciones")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Telefono> builder)
    {
        builder.Property(e => e.NumeroTelefono).HasColumnType("varchar(10)").IsRequired();
        builder.HasIndex(e => e.NumeroTelefono).IsUnique().HasDatabaseName("UQ_Telefonos_NumeroTelefono");
        builder.HasOne(e => e.TipoTelefono)
            .WithMany()
            .HasForeignKey(e => e.IdTipoTelefono)
            .HasConstraintName("FK_Telefonos_TipoTelefonos_IdTipoTelefono");
        builder.HasOne<Contacto>()
            .WithMany()
            .HasForeignKey(e => e.IdContacto)
            .IsRequired(false)
            .HasConstraintName("FK_Telefonos_Contactos_IdContacto");
        builder.HasOne<Afiliado>()
            .WithMany()
            .HasForeignKey(e => e.IdAfiliado)
            .IsRequired(false)
            .HasConstraintName("FK_Telefonos_Afiliados_IdAfiliado");
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Telefonos_Propietario",
            "([IdContacto] IS NOT NULL AND [IdAfiliado] IS NULL) OR ([IdContacto] IS NULL AND [IdAfiliado] IS NOT NULL)"));
    }
}
