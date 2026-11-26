using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.ARS;

public class TipoServicioConfiguracion() : ConfiguracionCatalogo<TipoServicio>("TiposServicios", "ARS")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<TipoServicio> builder)
    {
    }
}
