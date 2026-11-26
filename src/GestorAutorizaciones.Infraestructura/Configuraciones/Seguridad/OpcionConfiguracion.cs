using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Infraestructura.Configuraciones.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Configuraciones.Seguridad;

public class OpcionConfiguracion() : ConfiguracionCatalogo<Opcion>("Opciones", "Seguridad")
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<Opcion> builder)
    {
    }
}
