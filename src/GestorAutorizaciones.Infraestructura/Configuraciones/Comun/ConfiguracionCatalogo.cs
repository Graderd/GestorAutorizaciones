using GestorAutorizaciones.Dominio.Entidades.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Comun;

public abstract class ConfiguracionCatalogo<T>(string tabla, string esquema) : ConfiguracionEntidadBase<T>(tabla, esquema)
    where T : EntidadCatalogo
{
    protected override void ConfigurarBase(EntityTypeBuilder<T> builder)
    {
        builder.Property(e => e.Codigo).HasColumnType("nvarchar(20)").IsRequired();
        builder.Property(e => e.Descripcion).HasColumnType("nvarchar(150)").IsRequired();
        builder.HasIndex(e => e.Codigo).IsUnique().HasDatabaseName($"UQ_{Tabla}_Codigo");
    }
}
