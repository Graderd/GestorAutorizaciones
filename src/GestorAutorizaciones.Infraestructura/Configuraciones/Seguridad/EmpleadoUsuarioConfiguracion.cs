using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Seguridad;

public class EmpleadoUsuarioConfiguracion() : ConfiguracionEntidadBase<EmpleadoUsuario>("EmpleadosUsuarios", "Seguridad")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<EmpleadoUsuario> builder)
    {
        builder.HasIndex(e => e.IdUsuario).IsUnique().HasDatabaseName("UQ_EmpleadosUsuarios_IdUsuario");
        builder.HasIndex(e => e.IdEmpleado).IsUnique().HasDatabaseName("UQ_EmpleadosUsuarios_IdEmpleado");
        builder.HasOne(e => e.Usuario)
            .WithMany()
            .HasForeignKey(e => e.IdUsuario)
            .HasConstraintName("FK_EmpleadosUsuarios_Usuarios_IdUsuario");
        builder.HasOne(e => e.Empleado)
            .WithMany()
            .HasForeignKey(e => e.IdEmpleado)
            .HasConstraintName("FK_EmpleadosUsuarios_Empleados_IdEmpleado");
    }
}
