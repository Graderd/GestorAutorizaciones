using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Localidades;

public class MunicipioConfiguracion() : ConfiguracionCatalogo<Municipio>("Municipios", "Localidades")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Municipio> builder)
    {
        builder.HasOne(e => e.Provincia)
            .WithMany()
            .HasForeignKey(e => e.IdProvincia)
            .HasConstraintName("FK_Municipios_Provincias_IdProvincia");
    }
}
