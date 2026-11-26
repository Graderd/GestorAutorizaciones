using GestorAutorizaciones.Dominio.Entidades.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Comun;

public abstract class ConfiguracionEntidadBase<T>(string tabla, string esquema) : IEntityTypeConfiguration<T>
    where T : EntidadBase<Guid>
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.ToTable(tabla, esquema);
        builder.HasKey(e => e.Id).HasName($"PK_{tabla}");
        builder.Property(e => e.Id)
            .HasDefaultValueSql("NEWSEQUENTIALID()", $"DF_{tabla}_Id");
        builder.Property(e => e.CreadoPor).HasColumnType("nvarchar(256)").IsRequired();
        builder.Property(e => e.FechaCreacion)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("SYSUTCDATETIME()", $"DF_{tabla}_FechaCreacion");
        builder.Property(e => e.UltimaActualizacionPor).HasColumnType("nvarchar(256)");
        builder.Property(e => e.UltimaFechaActualizacion).HasColumnType("datetime2(7)");
        builder.Property(e => e.Activo)
            .HasDefaultValue(true, $"DF_{tabla}_Activo")
            .HasSentinel(true);

        ConfigurarBase(builder);
        ConfigurarEntidad(builder);
    }

    protected string Tabla => tabla;

    protected virtual void ConfigurarBase(EntityTypeBuilder<T> builder)
    {
    }

    protected abstract void ConfigurarEntidad(EntityTypeBuilder<T> builder);
}
