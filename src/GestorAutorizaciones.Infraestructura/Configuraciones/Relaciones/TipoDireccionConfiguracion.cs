using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Relaciones;

public class TipoDireccionConfiguracion() : ConfiguracionCatalogo<TipoDireccion>("TipoDirecciones", "Relaciones")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<TipoDireccion> builder)
    {
    }
}
