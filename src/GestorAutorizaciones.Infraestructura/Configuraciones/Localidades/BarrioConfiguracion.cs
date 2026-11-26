using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Localidades;

public class BarrioConfiguracion() : ConfiguracionCatalogo<Barrio>("Barrios", "Localidades")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Barrio> builder)
    {
        builder.HasOne(e => e.Seccion)
            .WithMany()
            .HasForeignKey(e => e.IdSeccion)
            .HasConstraintName("FK_Barrios_Secciones_IdSeccion");
    }
}
