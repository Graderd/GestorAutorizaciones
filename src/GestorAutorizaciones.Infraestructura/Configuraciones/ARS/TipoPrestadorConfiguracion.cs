using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class TipoPrestadorConfiguracion() : ConfiguracionCatalogo<TipoPrestador>("TiposPrestadores", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<TipoPrestador> builder)
    {
    }
}
