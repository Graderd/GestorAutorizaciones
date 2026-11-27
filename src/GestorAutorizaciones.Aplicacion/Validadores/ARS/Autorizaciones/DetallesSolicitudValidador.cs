using FluentValidation;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Aplicacion.Validadores.ARS.Autorizaciones;

public class DetallesSolicitudValidador : AbstractValidator<IConDetallesSolicitud>
{
    public DetallesSolicitudValidador()
    {
        RuleFor(x => x.Detalles)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(MensajesValidacion.AUTORIZACION_SIN_DETALLES)
            .Must(detalles => detalles.Count <= LimitesNegocio.MAXIMO_DETALLES).WithMessage(MensajesValidacion.DETALLES_EXCEDEN_MAXIMO)
            .Must(SinServiciosRepetidos).WithMessage(MensajesValidacion.SERVICIO_REPETIDO);
        RuleForEach(x => x.Detalles)
            .NotNull().WithMessage(MensajesValidacion.DETALLE_NULO)
            .SetValidator(new DetalleSolicitudValidador());
    }

    private static bool SinServiciosRepetidos(List<DetalleSolicitudDto> detalles)
    {
        var presentes = detalles.Where(d => d is not null).ToList();
        return presentes.Select(d => d.IdServicio).Distinct().Count() == presentes.Count;
    }
}
