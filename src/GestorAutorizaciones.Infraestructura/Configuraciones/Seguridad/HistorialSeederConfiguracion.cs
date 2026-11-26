using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Seguridad;

public class HistorialSeederConfiguracion() : ConfiguracionEntidadBase<HistorialSeeder>("HistorialSeeders", "Seguridad")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<HistorialSeeder> builder)
    {
        builder.Property(e => e.NombreArchivo).HasColumnType("nvarchar(260)").IsRequired();
        builder.HasIndex(e => e.NombreArchivo).IsUnique().HasDatabaseName("UQ_HistorialSeeders_NombreArchivo");
        builder.Property(e => e.FechaEjecucion).HasColumnType("datetime2").IsRequired();
    }
}
