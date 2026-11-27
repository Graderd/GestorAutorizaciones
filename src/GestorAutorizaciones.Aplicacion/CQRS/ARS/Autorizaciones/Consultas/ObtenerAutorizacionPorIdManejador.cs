using System.Text.Json;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Dominio.Enumerables;
using GestorAutorizaciones.Dominio.Excepciones;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Consultas;

public class ObtenerAutorizacionPorIdManejador(
    IConsultasAutorizaciones consultas,
    IColaAuditoria colaAuditoria,
    IServicioAutenticacion servicioAutenticacion,
    TimeProvider proveedorTiempo)
    : IRequestHandler<ObtenerAutorizacionPorIdConsulta, AutorizacionDto>
{
    private const string TABLA_AUTORIZACIONES = "Autorizaciones";

    public async Task<AutorizacionDto> Handle(ObtenerAutorizacionPorIdConsulta request, CancellationToken cancellationToken)
    {
        var autorizacion = await consultas.ObtenerPorIdAsync(request.Id, cancellationToken)
            ?? throw new ExcepcionNoEncontrado(MensajesValidacion.AUTORIZACION_NO_EXISTE);

        colaAuditoria.Encolar(new RegistroAuditoria
        {
            IdUsuario = servicioAutenticacion.IdUsuario,
            Tipo = TipoAuditoria.Consultar,
            NombreTabla = TABLA_AUTORIZACIONES,
            FechaHora = proveedorTiempo.GetUtcNow().UtcDateTime,
            ValoresConsultados = JsonSerializer.Serialize(autorizacion),
            PrimaryKey = request.Id.ToString()
        });

        return autorizacion;
    }
}
