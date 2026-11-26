using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Localidades;

public class SubBarrioConfiguracion() : ConfiguracionCatalogo<SubBarrio>("SubBarrios", "Localidades")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<SubBarrio> builder)
    {
        builder.HasOne(e => e.Barrio)
            .WithMany()
            .HasForeignKey(e => e.IdBarrio)
            .HasConstraintName("FK_SubBarrios_Barrios_IdBarrio");
    }
}
