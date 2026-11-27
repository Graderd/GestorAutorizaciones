using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Excepciones;

namespace GestorAutorizaciones.Aplicacion.Utilidades;

public record ReferenciasAutorizacion(
    Afiliado? Afiliado,
    Prestador Prestador,
    Intermediario Intermediario,
    Dictionary<Guid, Servicio> Servicios);

public class ValidadorReferenciasAutorizacion(
    IRepositorioBase<Afiliado> repositorioAfiliados,
    IRepositorioBase<Prestador> repositorioPrestadores,
    IRepositorioBase<Intermediario> repositorioIntermediarios,
    IRepositorioBase<Servicio> repositorioServicios,
    IRepositorioBase<TipoPrestadorTipoServicio> repositorioCompatibilidades)
{
    private const string CAMPO_AFILIADO = nameof(CrearAutorizacionComando.IdAfiliado);
    private const string CAMPO_PRESTADOR = nameof(CrearAutorizacionComando.IdPrestador);
    private const string CAMPO_INTERMEDIARIO = nameof(CrearAutorizacionComando.IdIntermediario);

    public async Task<ReferenciasAutorizacion> ValidarAsync(
        Guid? idAfiliado,
        Guid idPrestador,
        Guid idIntermediario,
        IReadOnlyList<DetalleSolicitudDto> detalles,
        CancellationToken cancelacion)
    {
        var datos = await CargarDatosAsync(idAfiliado, idPrestador, idIntermediario, detalles);
        Validar(idAfiliado.HasValue, detalles, datos);
        return new ReferenciasAutorizacion(datos.Afiliado, datos.Prestador!, datos.Intermediario!, datos.Servicios);
    }

    private async Task<DatosSolicitud> CargarDatosAsync(Guid? idAfiliado, Guid idPrestador, Guid idIntermediario, IReadOnlyList<DetalleSolicitudDto> detalles)
    {
        var afiliado = idAfiliado.HasValue
            ? await repositorioAfiliados.ObtenerPorIdAsync(idAfiliado.Value, new RepositorioFiltroBase<Afiliado>
            {
                Inclusiones = [a => a.Persona, a => a.Contratante],
                SinSeguimiento = false
            })
            : null;
        var prestador = await repositorioPrestadores.ObtenerPorIdAsync(idPrestador, new RepositorioFiltroBase<Prestador>
        {
            Inclusiones = [p => p.TipoPrestador, p => p.Contacto.Persona!, p => p.Contacto.Empresa!],
            SinSeguimiento = false
        });
        var intermediario = await repositorioIntermediarios.ObtenerPorIdAsync(idIntermediario, new RepositorioFiltroBase<Intermediario>
        {
            SinSeguimiento = false
        });

        var idsServicios = detalles.Select(d => d.IdServicio).Distinct().ToList();
        var servicios = (await repositorioServicios.ObtenerListado(new RepositorioFiltroBase<Servicio>
        {
            Filtro = s => idsServicios.Contains(s.Id),
            Inclusiones = [s => s.TipoServicio],
            SinSeguimiento = false
        }))
            .Where(s => idsServicios.Contains(s.Id))
            .ToDictionary(s => s.Id);

        var tiposCompatibles = new HashSet<Guid>();
        if (prestador is not null)
        {
            var idTipoPrestador = prestador.IdTipoPrestador;
            var compatibilidades = await repositorioCompatibilidades.ObtenerListado(new RepositorioFiltroBase<TipoPrestadorTipoServicio>
            {
                Filtro = c => c.IdTipoPrestador == idTipoPrestador && c.Activo
            });
            tiposCompatibles.UnionWith(compatibilidades
                .Where(c => c.IdTipoPrestador == idTipoPrestador && c.Activo)
                .Select(c => c.IdTipoServicio));
        }

        return new DatosSolicitud(afiliado, prestador, intermediario, servicios, tiposCompatibles);
    }

    private static void Validar(bool validarAfiliado, IReadOnlyList<DetalleSolicitudDto> detalles, DatosSolicitud datos)
    {
        var errores = new Dictionary<string, List<string>>();

        if (validarAfiliado)
        {
            if (datos.Afiliado is not { Activo: true })
            {
                Agregar(errores, CAMPO_AFILIADO, MensajesValidacion.AFILIADO_NO_EXISTE);
            }
            else if (datos.Afiliado.Contratante is not { Activo: true })
            {
                Agregar(errores, CAMPO_AFILIADO, MensajesValidacion.CONTRATANTE_INACTIVO);
            }
        }

        var prestadorValido = datos.Prestador is { Activo: true };
        if (!prestadorValido)
        {
            Agregar(errores, CAMPO_PRESTADOR, MensajesValidacion.PRESTADOR_NO_EXISTE);
        }

        if (datos.Intermediario is not { Activo: true })
        {
            Agregar(errores, CAMPO_INTERMEDIARIO, MensajesValidacion.INTERMEDIARIO_NO_EXISTE);
        }

        for (var indice = 0; indice < detalles.Count; indice++)
        {
            var campo = $"{nameof(CrearAutorizacionComando.Detalles)}[{indice}].{nameof(DetalleSolicitudDto.IdServicio)}";
            if (!datos.Servicios.TryGetValue(detalles[indice].IdServicio, out var servicio) || !servicio.Activo)
            {
                Agregar(errores, campo, MensajesValidacion.SERVICIO_NO_EXISTE);
            }
            else if (prestadorValido && !datos.TiposCompatibles.Contains(servicio.IdTipoServicio))
            {
                Agregar(errores, campo, MensajesValidacion.SERVICIO_NO_COMPATIBLE_CON_PRESTADOR);
            }
        }

        if (errores.Count > 0)
        {
            throw new ExcepcionValidacion(errores.ToDictionary(e => e.Key, e => e.Value.ToArray()));
        }
    }

    private static void Agregar(Dictionary<string, List<string>> errores, string campo, string mensaje)
    {
        if (!errores.TryGetValue(campo, out var mensajes))
        {
            mensajes = [];
            errores[campo] = mensajes;
        }

        mensajes.Add(mensaje);
    }

    private sealed record DatosSolicitud(
        Afiliado? Afiliado,
        Prestador? Prestador,
        Intermediario? Intermediario,
        Dictionary<Guid, Servicio> Servicios,
        HashSet<Guid> TiposCompatibles);
}
