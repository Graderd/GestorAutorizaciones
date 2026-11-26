using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Localidades;

public class RegionConfiguracion() : ConfiguracionCatalogo<Region>("Regiones", "Localidades")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Region> builder)
    {
        builder.HasOne(e => e.Pais)
            .WithMany()
            .HasForeignKey(e => e.IdPais)
            .HasConstraintName("FK_Regiones_Paises_IdPais");
    }
}
