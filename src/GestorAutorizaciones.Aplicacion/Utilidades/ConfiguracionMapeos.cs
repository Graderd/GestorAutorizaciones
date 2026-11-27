using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using Mapster;

namespace GestorAutorizaciones.Aplicacion.Utilidades;

public static class ConfiguracionMapeos
{
    public static TypeAdapterConfig Crear()
    {
        var configuracion = new TypeAdapterConfig();

        configuracion.NewConfig<AutorizacionDetalle, AutorizacionDetalleDto>()
            .Map(d => d.CodigoServicio, s => s.Servicio.Codigo)
            .Map(d => d.DescripcionServicio, s => s.Servicio.Descripcion)
            .Map(d => d.CodigoTipoServicio, s => s.Servicio.TipoServicio.Codigo);

        configuracion.NewConfig<Autorizacion, AutorizacionDto>()
            .Map(d => d.NumeroAfiliado, s => s.Afiliado.NumeroAfiliado)
            .Map(d => d.NombreAfiliado, s => s.Afiliado.Persona.Nombre + " " + s.Afiliado.Persona.Apellido)
            .Map(d => d.NombrePrestador, s => s.Prestador.Contacto.Persona != null
                ? s.Prestador.Contacto.Persona.Nombre + " " + s.Prestador.Contacto.Persona.Apellido
                : s.Prestador.Contacto.Empresa != null ? s.Prestador.Contacto.Empresa.Nombre : string.Empty)
            .Map(d => d.Version, s => Convert.ToBase64String(s.VersionFila))
            .Map(d => d.Detalles, s => s.Detalles);

        configuracion.Compile();
        return configuracion;
    }
}
