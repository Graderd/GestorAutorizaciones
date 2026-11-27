using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Eventos.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Aplicacion.Interfaces.UnidadDeTrabajo;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Excepciones;
using MapsterMapper;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;

public class InactivarAutorizacionManejador(
    IRepositorioAutorizaciones repositorioAutorizaciones,
    IUnidadDeTrabajo unidadDeTrabajo,
    IPublicadorEventos publicador,
    IServicioAutenticacion servicioAutenticacion,
    TimeProvider proveedorTiempo,
    IMapper mapeador) : IRequestHandler<InactivarAutorizacionComando, AutorizacionDto>
{
    public async Task<AutorizacionDto> Handle(InactivarAutorizacionComando request, CancellationToken cancellationToken)
    {
        var autorizacion = await repositorioAutorizaciones.ObtenerConDetallesAsync(request.Id, cancellationToken)
            ?? throw new ExcepcionNoEncontrado(MensajesValidacion.AUTORIZACION_NO_EXISTE);
        repositorioAutorizaciones.EstablecerVersionOriginal(autorizacion, request.VersionFila);

        var ahora = proveedorTiempo.GetUtcNow().UtcDateTime;
        autorizacion.Inactivar(request.Motivo, ahora);
        repositorioAutorizaciones.MarcarModificada(autorizacion);

        await publicador.PublicarAsync(
            new AutorizacionInactivada(
                autorizacion.Id,
                autorizacion.NumeroAutorizacion,
                autorizacion.IdAfiliado,
                autorizacion.IdPrestador,
                autorizacion.IdContratante,
                autorizacion.MontoReclamadoTotal,
                autorizacion.MontoArsTotal,
                autorizacion.MontoAfiliadoTotal,
                autorizacion.Activo,
                ahora,
                servicioAutenticacion.NombreUsuario,
                request.Motivo),
            cancellationToken);
        await unidadDeTrabajo.GuardarCambiosAsync(cancellationToken);

        return mapeador.Map<AutorizacionDto>(autorizacion);
    }
}
