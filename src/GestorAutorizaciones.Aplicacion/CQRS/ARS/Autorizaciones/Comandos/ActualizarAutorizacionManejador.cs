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

public class ActualizarAutorizacionManejador(
    IRepositorioAutorizaciones repositorioAutorizaciones,
    ValidadorReferenciasAutorizacion validadorReferencias,
    IUnidadDeTrabajo unidadDeTrabajo,
    ICalculadoraDistribucionMontos calculadora,
    IPublicadorEventos publicador,
    IServicioAutenticacion servicioAutenticacion,
    TimeProvider proveedorTiempo,
    IMapper mapeador) : IRequestHandler<ActualizarAutorizacionComando, AutorizacionDto>
{
    public async Task<AutorizacionDto> Handle(ActualizarAutorizacionComando request, CancellationToken cancellationToken)
    {
        var autorizacion = await repositorioAutorizaciones.ObtenerConDetallesAsync(request.Id, cancellationToken)
            ?? throw new ExcepcionNoEncontrado(MensajesValidacion.AUTORIZACION_NO_EXISTE);
        repositorioAutorizaciones.EstablecerVersionOriginal(autorizacion, request.VersionFila);
        autorizacion.AsegurarEditable();

        var referencias = await validadorReferencias.ValidarAsync(
            null, request.IdPrestador, request.IdIntermediario, request.Detalles, cancellationToken);

        var distribuciones = new List<(Guid IdServicio, DistribucionMonto Distribucion)>(request.Detalles.Count);
        foreach (var detalle in request.Detalles)
        {
            var servicio = referencias.Servicios[detalle.IdServicio];
            var distribucion = await calculadora.CalcularAsync(servicio.IdTipoServicio, detalle.MontoReclamado, autorizacion.FechaAutorizacion, cancellationToken);
            distribuciones.Add((detalle.IdServicio, distribucion));
        }

        autorizacion.CambiarParticipantes(referencias.Prestador.Id, referencias.Intermediario.Id);
        autorizacion.Prestador = referencias.Prestador;
        autorizacion.Intermediario = referencias.Intermediario;
        autorizacion.ReemplazarDetalles(distribuciones);
        foreach (var detalle in autorizacion.Detalles)
        {
            detalle.Servicio = referencias.Servicios[detalle.IdServicio];
        }

        repositorioAutorizaciones.MarcarModificada(autorizacion);

        await publicador.PublicarAsync(
            new AutorizacionActualizada(
                autorizacion.Id,
                autorizacion.NumeroAutorizacion,
                autorizacion.IdAfiliado,
                autorizacion.IdPrestador,
                autorizacion.IdContratante,
                autorizacion.MontoReclamadoTotal,
                autorizacion.MontoArsTotal,
                autorizacion.MontoAfiliadoTotal,
                autorizacion.Activo,
                proveedorTiempo.GetUtcNow().UtcDateTime,
                servicioAutenticacion.NombreUsuario),
            cancellationToken);
        await unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        return mapeador.Map<AutorizacionDto>(autorizacion);
    }
}
