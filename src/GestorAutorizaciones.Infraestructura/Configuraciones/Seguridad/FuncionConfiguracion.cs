using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Seguridad;

public class FuncionConfiguracion() : ConfiguracionCatalogo<Funcion>("Funciones", "Seguridad")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Funcion> builder)
    {
        builder.HasOne(e => e.Opcion)
            .WithMany()
            .HasForeignKey(e => e.IdOpcion)
            .HasConstraintName("FK_Funciones_Opciones_IdOpcion");
    }
}
