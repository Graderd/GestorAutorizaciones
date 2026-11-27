using System.Text.Json;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Dominio.Enumerables;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Consultas;

public class ListarAutorizacionesManejador(
    IConsultasAutorizaciones consultas,
    IColaAuditoria colaAuditoria,
    IServicioAutenticacion servicioAutenticacion,
    TimeProvider proveedorTiempo)
    : IRequestHandler<ListarAutorizacionesConsulta, RespuestaPaginacionBase<AutorizacionListadoDto>>
{
    private const string TABLA_AUTORIZACIONES = "Autorizaciones";

    public async Task<RespuestaPaginacionBase<AutorizacionListadoDto>> Handle(ListarAutorizacionesConsulta request, CancellationToken cancellationToken)
    {
        var resultado = await consultas.ListarAsync(request.Filtro, cancellationToken);

        colaAuditoria.Encolar(new RegistroAuditoria
        {
            IdUsuario = servicioAutenticacion.IdUsuario,
            Tipo = TipoAuditoria.Consultar,
            NombreTabla = TABLA_AUTORIZACIONES,
            FechaHora = proveedorTiempo.GetUtcNow().UtcDateTime,
            ValoresConsultados = JsonSerializer.Serialize(new { filtro = request.Filtro, cantidad = resultado.Elementos.Count }),
            PrimaryKey = string.Empty
        });

        return resultado;
    }
}
