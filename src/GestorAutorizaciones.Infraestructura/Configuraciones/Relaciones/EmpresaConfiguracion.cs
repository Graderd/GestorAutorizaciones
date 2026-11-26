using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Relaciones;

public class EmpresaConfiguracion() : ConfiguracionEntidadBase<Empresa>("Empresas", "Relaciones")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Empresa> builder)
    {
        builder.Property(e => e.Nombre).HasColumnType("nvarchar(200)").IsRequired();
        builder.Property(e => e.RNC).HasColumnType("char(9)").IsRequired();
        builder.Property(e => e.FechaConstitucion).HasColumnType("date").IsRequired();
        builder.HasIndex(e => e.RNC).IsUnique().HasDatabaseName("UQ_Empresas_RNC");
    }
}
