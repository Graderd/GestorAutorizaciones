using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Seguridad;

public class EmpleadoConfiguracion() : ConfiguracionEntidadBase<Empleado>("Empleados", "Seguridad")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Empleado> builder)
    {
        builder.Property(e => e.Codigo).HasColumnType("nvarchar(20)").IsRequired();
        builder.HasIndex(e => e.Codigo).IsUnique().HasDatabaseName("UQ_Empleados_Codigo");
        builder.Property(e => e.FechaIngreso).HasColumnType("date").IsRequired();
        builder.HasOne(e => e.Contacto)
            .WithMany()
            .HasForeignKey(e => e.IdContacto)
            .HasConstraintName("FK_Empleados_Contactos_IdContacto");
    }
}
