using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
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

        configuracion.NewConfig<Afiliado, AfiliadoDto>()
            .Map(d => d.NumeroDocumento, s => s.Persona.NumeroDocumento)
            .Map(d => d.NombreCompleto, s => s.Persona.Nombre + " " + s.Persona.Apellido)
            .Map(d => d.CodigoTipoAfiliado, s => s.TipoAfiliado.Codigo);

        configuracion.NewConfig<Prestador, PrestadorDto>()
            .Map(d => d.Nombre, s => s.Contacto.Persona != null
                ? s.Contacto.Persona.Nombre + " " + s.Contacto.Persona.Apellido
                : s.Contacto.Empresa != null ? s.Contacto.Empresa.Nombre : string.Empty)
            .Map(d => d.CodigoTipoPrestador, s => s.TipoPrestador.Codigo);

        configuracion.NewConfig<Intermediario, IntermediarioDto>()
            .Map(d => d.Nombre, s => s.Contacto.Persona != null
                ? s.Contacto.Persona.Nombre + " " + s.Contacto.Persona.Apellido
                : s.Contacto.Empresa != null ? s.Contacto.Empresa.Nombre : string.Empty);

        configuracion.NewConfig<Contratante, ContratanteDto>()
            .Map(d => d.Nombre, s => s.Contacto.Persona != null
                ? s.Contacto.Persona.Nombre + " " + s.Contacto.Persona.Apellido
                : s.Contacto.Empresa != null ? s.Contacto.Empresa.Nombre : string.Empty);

        configuracion.NewConfig<Servicio, ServicioDto>()
            .Map(d => d.CodigoTipoServicio, s => s.TipoServicio.Codigo);

        configuracion.Compile();
        return configuracion;
    }
}
