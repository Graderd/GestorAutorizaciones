using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Localidades;

public class PaisConfiguracion() : ConfiguracionCatalogo<Pais>("Paises", "Localidades")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Pais> builder)
    {
        builder.Property(e => e.Acronimo).HasColumnType("nvarchar(10)");
        builder.Property(e => e.Denonimo).HasColumnType("nvarchar(100)");
    }
}
