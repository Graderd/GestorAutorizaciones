using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Seguridad;

public class PermisoConfiguracion() : ConfiguracionCatalogo<Permiso>("Permisos", "Seguridad")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Permiso> builder)
    {
        builder.HasOne(e => e.Funcion)
            .WithMany()
            .HasForeignKey(e => e.IdFuncion)
            .HasConstraintName("FK_Permisos_Funciones_IdFuncion");
    }
}
