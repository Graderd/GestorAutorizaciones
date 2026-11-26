using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Localidades;

public class DistritoConfiguracion() : ConfiguracionCatalogo<Distrito>("Distritos", "Localidades")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Distrito> builder)
    {
        builder.HasOne(e => e.Municipio)
            .WithMany()
            .HasForeignKey(e => e.IdMunicipio)
            .HasConstraintName("FK_Distritos_Municipios_IdMunicipio");
    }
}
