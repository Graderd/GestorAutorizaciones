using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Relaciones;

public class TipoTelefonoConfiguracion() : ConfiguracionCatalogo<TipoTelefono>("TipoTelefonos", "Relaciones")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<TipoTelefono> builder)
    {
    }
}
