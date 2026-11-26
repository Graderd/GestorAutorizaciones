using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Localidades;

public class SeccionConfiguracion() : ConfiguracionCatalogo<Seccion>("Secciones", "Localidades")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Seccion> builder)
    {
        builder.HasOne(e => e.Distrito)
            .WithMany()
            .HasForeignKey(e => e.IdDistrito)
            .HasConstraintName("FK_Secciones_Distritos_IdDistrito");
    }
}
