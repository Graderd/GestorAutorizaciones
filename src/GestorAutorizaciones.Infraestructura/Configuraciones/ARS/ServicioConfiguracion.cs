using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class ServicioConfiguracion() : ConfiguracionCatalogo<Servicio>("Servicios", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Servicio> builder)
    {
        builder.HasOne(e => e.TipoServicio)
            .WithMany()
            .HasForeignKey(e => e.IdTipoServicio)
            .HasConstraintName("FK_Servicios_TiposServicios_IdTipoServicio");
    }
}
