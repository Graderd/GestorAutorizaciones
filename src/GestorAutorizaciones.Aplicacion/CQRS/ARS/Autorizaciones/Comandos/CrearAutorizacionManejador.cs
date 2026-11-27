using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Eventos.ARS;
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
    ValidadorReferenciasAutorizacion validadorReferencias,
    IUnidadDeTrabajo unidadDeTrabajo,
    ICalculadoraDistribucionMontos calculadora,
    IPublicadorEventos publicador,
    IServicioAutenticacion servicioAutenticacion,
    TimeProvider proveedorTiempo,
    IMapper mapeador) : IRequestHandler<CrearAutorizacionComando, ResultadoCreacionAutorizacion>
{
    public async Task<ResultadoCreacionAutorizacion> Handle(CrearAutorizacionComando request, CancellationToken cancellationToken)
    {
        var hash = GeneradorHashSolicitud.Calcular(request);
        var existente = await repositorioAutorizaciones.ObtenerPorClaveIdempotenciaAsync(request.ClaveIdempotencia, cancellationToken);
        if (existente is not null)
        {
            return ResponderRepetida(existente, hash);
        }

        var referencias = await validadorReferencias.ValidarAsync(
            request.IdAfiliado, request.IdPrestador, request.IdIntermediario, request.Detalles, cancellationToken);

        var fechaUtc = proveedorTiempo.GetUtcNow().UtcDateTime;
        var distribuciones = new List<(Guid IdServicio, DistribucionMonto Distribucion)>(request.Detalles.Count);
        foreach (var detalle in request.Detalles)
        {
            var servicio = referencias.Servicios[detalle.IdServicio];
            var distribucion = await calculadora.CalcularAsync(servicio.IdTipoServicio, detalle.MontoReclamado, fechaUtc, cancellationToken);
            distribuciones.Add((detalle.IdServicio, distribucion));
        }

        var afiliado = referencias.Afiliado!;
        var prestador = referencias.Prestador;
        var intermediario = referencias.Intermediario;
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
            detalle.Servicio = referencias.Servicios[detalle.IdServicio];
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
}
