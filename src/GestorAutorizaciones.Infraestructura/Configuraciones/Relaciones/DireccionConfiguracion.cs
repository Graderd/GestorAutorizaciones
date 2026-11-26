using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Relaciones;

public class DireccionConfiguracion() : ConfiguracionEntidadBase<Direccion>("Direcciones", "Relaciones")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Direccion> builder)
    {
        builder.Property(e => e.Calle).HasColumnType("nvarchar(200)").IsRequired();
        builder.Property(e => e.NumeroCalle).HasColumnType("nvarchar(20)").IsRequired().HasDefaultValue("1");
        builder.Property(e => e.NumeroCasaApartamento).HasColumnType("nvarchar(50)");
        builder.Property(e => e.Referencia).HasColumnType("nvarchar(500)");
        builder.HasOne(e => e.TipoDireccion)
            .WithMany()
            .HasForeignKey(e => e.IdTipoDireccion)
            .HasConstraintName("FK_Direcciones_TipoDirecciones_IdTipoDireccion");
        builder.HasOne<Contacto>()
            .WithMany()
            .HasForeignKey(e => e.IdContacto)
            .IsRequired(false)
            .HasConstraintName("FK_Direcciones_Contactos_IdContacto");
        builder.HasOne<Afiliado>()
            .WithMany()
            .HasForeignKey(e => e.IdAfiliado)
            .IsRequired(false)
            .HasConstraintName("FK_Direcciones_Afiliados_IdAfiliado");
        builder.HasOne<Barrio>()
            .WithMany()
            .HasForeignKey(e => e.IdBarrio)
            .HasConstraintName("FK_Direcciones_Barrios_IdBarrio");
        builder.HasOne<SubBarrio>()
            .WithMany()
            .HasForeignKey(e => e.IdSubBarrio)
            .IsRequired(false)
            .HasConstraintName("FK_Direcciones_SubBarrios_IdSubBarrio");
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Direcciones_Propietario",
            "([IdContacto] IS NOT NULL AND [IdAfiliado] IS NULL) OR ([IdContacto] IS NULL AND [IdAfiliado] IS NOT NULL)"));
    }
}
