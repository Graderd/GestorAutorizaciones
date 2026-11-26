using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Relaciones;

public class PersonaConfiguracion() : ConfiguracionEntidadBase<Persona>("Personas", "Relaciones")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Persona> builder)
    {
        builder.Property(e => e.Nombre).HasColumnType("nvarchar(100)").IsRequired();
        builder.Property(e => e.Apellido).HasColumnType("nvarchar(100)").IsRequired();
        builder.Property(e => e.NumeroDocumento).HasColumnType("char(11)").IsRequired();
        builder.Property(e => e.FechaNacimiento).HasColumnType("date").IsRequired();
        builder.HasIndex(e => e.NumeroDocumento).IsUnique().HasDatabaseName("UQ_Personas_NumeroDocumento");
    }
}
