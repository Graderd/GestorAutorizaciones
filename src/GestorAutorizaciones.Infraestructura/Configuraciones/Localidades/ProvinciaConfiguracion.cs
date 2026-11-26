using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Localidades;

public class ProvinciaConfiguracion() : ConfiguracionCatalogo<Provincia>("Provincias", "Localidades")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Provincia> builder)
    {
        builder.HasOne(e => e.Pais)
            .WithMany()
            .HasForeignKey(e => e.IdPais)
            .HasConstraintName("FK_Provincias_Paises_IdPais");
        builder.HasOne(e => e.Region)
            .WithMany()
            .HasForeignKey(e => e.IdRegion)
            .IsRequired(false)
            .HasConstraintName("FK_Provincias_Regiones_IdRegion");
    }
}
