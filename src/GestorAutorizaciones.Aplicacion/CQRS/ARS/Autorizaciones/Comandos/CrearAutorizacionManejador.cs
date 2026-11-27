using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Eventos.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Aplicacion.Interfaces.UnidadDeTrabajo;
using GestorAutorizaciones.Aplicacion.Utilidades;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Excepciones;
using MapsterMapper;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;

public class CrearAutorizacionManejador(
    IRepositorioAutorizaciones repositorioAutorizaciones,
    IRepositorioBase<Afiliado> repositorioAfiliados,
    IRepositorioBase<Prestador> repositorioPrestadores,
    IRepositorioBase<Intermediario> repositorioIntermediarios,
    IRepositorioBase<Servicio> repositorioServicios,
    IRepositorioBase<TipoPrestadorTipoServicio> repositorioCompatibilidades,
    IUnidadDeTrabajo unidadDeTrabajo,
    ICalculadoraDistribucionMontos calculadora,
    IPublicadorEventos publicador,
    IServicioAutenticacion servicioAutenticacion,
    TimeProvider proveedorTiempo,
    IMapper mapeador) : IRequestHandler<CrearAutorizacionComando, ResultadoCreacionAutorizacion>
{
    private const string CAMPO_AFILIADO = nameof(CrearAutorizacionComando.IdAfiliado);
    private const string CAMPO_PRESTADOR = nameof(CrearAutorizacionComando.IdPrestador);
    private const string CAMPO_INTERMEDIARIO = nameof(CrearAutorizacionComando.IdIntermediario);

    public async Task<ResultadoCreacionAutorizacion> Handle(CrearAutorizacionComando request, CancellationToken cancellationToken)
    {
        var hash = GeneradorHashSolicitud.Calcular(request);
        var existente = await repositorioAutorizaciones.ObtenerPorClaveIdempotenciaAsync(request.ClaveIdempotencia, cancellationToken);
        if (existente is not null)
        {
            return ResponderRepetida(existente, hash);
        }

        var datos = await CargarDatosAsync(request);
        Validar(request, datos);

        var fechaUtc = proveedorTiempo.GetUtcNow().UtcDateTime;
        var distribuciones = new List<(Guid IdServicio, DistribucionMonto Distribucion)>(request.Detalles.Count);
        foreach (var detalle in request.Detalles)
        {
            var servicio = datos.Servicios[detalle.IdServicio];
            var distribucion = await calculadora.CalcularAsync(servicio.IdTipoServicio, detalle.MontoReclamado, fechaUtc, cancellationToken);
            distribuciones.Add((detalle.IdServicio, distribucion));
        }

        var afiliado = datos.Afiliado!;
        var prestador = datos.Prestador!;
        var intermediario = datos.Intermediario!;
        var autorizacion = new Autorizacion
        {
            Id = GeneradorIdSecuencial.Generar(),
            IdAfiliado = afiliado.Id,
            IdPrestador = prestador.Id,
            IdIntermediario = intermediario.Id,
            IdContratante = afiliado.IdContratante,
            FechaAutorizacion = fechaUtc,
            ClaveIdempotencia = request.ClaveIdempotencia,
            HashSolicitud = hash,
            Afiliado = afiliado,
            Prestador = prestador,
            Intermediario = intermediario,
            Contratante = afiliado.Contratante
        };
        autorizacion.ReemplazarDetalles(distribuciones);
        foreach (var detalle in autorizacion.Detalles)
        {
            detalle.Servicio = datos.Servicios[detalle.IdServicio];
        }

        autorizacion.NumeroAutorizacion = await repositorioAutorizaciones.GenerarNumeroAsync(cancellationToken);
        await repositorioAutorizaciones.AgregarAsync(autorizacion);
        await publicador.PublicarAsync(
            new AutorizacionCreada(
                autorizacion.Id,
                autorizacion.NumeroAutorizacion,
                autorizacion.IdAfiliado,
                autorizacion.IdPrestador,
                autorizacion.IdContratante,
                autorizacion.MontoReclamadoTotal,
                autorizacion.MontoArsTotal,
                autorizacion.MontoAfiliadoTotal,
                autorizacion.Activo,
                fechaUtc,
                servicioAutenticacion.NombreUsuario),
            cancellationToken);

        try
        {
            await unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);
        }
        catch (ExcepcionConflicto excepcion) when (excepcion.Message == MensajesValidacion.REGISTRO_DUPLICADO)
        {
            unidadDeTrabajo.DescartarCambios();
            var ganadora = await repositorioAutorizaciones.ObtenerPorClaveIdempotenciaAsync(request.ClaveIdempotencia, cancellationToken);
            if (ganadora is null)
            {
                throw;
            }

            return ResponderRepetida(ganadora, hash);
        }

        return new ResultadoCreacionAutorizacion(mapeador.Map<AutorizacionDto>(autorizacion), false);
    }

    private ResultadoCreacionAutorizacion ResponderRepetida(Autorizacion existente, string hash)
    {
        if (!string.Equals(existente.HashSolicitud, hash, StringComparison.Ordinal))
        {
            throw new ExcepcionConflicto(MensajesValidacion.CLAVE_IDEMPOTENCIA_REUTILIZADA);
        }

        return new ResultadoCreacionAutorizacion(mapeador.Map<AutorizacionDto>(existente), true);
    }

    private async Task<DatosSolicitud> CargarDatosAsync(CrearAutorizacionComando request)
    {
        var afiliado = await repositorioAfiliados.ObtenerPorIdAsync(request.IdAfiliado, new RepositorioFiltroBase<Afiliado>
        {
            Inclusiones = [a => a.Persona, a => a.Contratante],
            SinSeguimiento = false
        });
        var prestador = await repositorioPrestadores.ObtenerPorIdAsync(request.IdPrestador, new RepositorioFiltroBase<Prestador>
        {
            Inclusiones = [p => p.TipoPrestador, p => p.Contacto.Persona!, p => p.Contacto.Empresa!],
            SinSeguimiento = false
        });
        var intermediario = await repositorioIntermediarios.ObtenerPorIdAsync(request.IdIntermediario, new RepositorioFiltroBase<Intermediario>
        {
            SinSeguimiento = false
        });

        var idsServicios = request.Detalles.Select(d => d.IdServicio).Distinct().ToList();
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

    private static void Validar(CrearAutorizacionComando request, DatosSolicitud datos)
    {
        var errores = new Dictionary<string, List<string>>();

        if (datos.Afiliado is not { Activo: true })
        {
            Agregar(errores, CAMPO_AFILIADO, MensajesValidacion.AFILIADO_NO_EXISTE);
        }
        else if (datos.Afiliado.Contratante is not { Activo: true })
        {
            Agregar(errores, CAMPO_AFILIADO, MensajesValidacion.CONTRATANTE_INACTIVO);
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

        for (var indice = 0; indice < request.Detalles.Count; indice++)
        {
            var campo = $"{nameof(CrearAutorizacionComando.Detalles)}[{indice}].{nameof(DetalleSolicitudDto.IdServicio)}";
            if (!datos.Servicios.TryGetValue(request.Detalles[indice].IdServicio, out var servicio) || !servicio.Activo)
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
