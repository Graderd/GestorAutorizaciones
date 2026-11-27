using FluentValidation;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Aplicacion.Validadores.ARS.Autorizaciones;

public class DetalleSolicitudValidador : AbstractValidator<DetalleSolicitudDto>
{
    public DetalleSolicitudValidador()
    {
        RuleFor(x => x.IdServicio).NotEmpty().WithMessage(MensajesValidacion.SERVICIO_REQUERIDO);
        RuleFor(x => x.MontoReclamado)
            .InclusiveBetween(LimitesNegocio.MONTO_MINIMO, LimitesNegocio.MONTO_MAXIMO)
            .WithMessage(MensajesValidacion.MONTO_FUERA_DE_RANGO);
        RuleFor(x => x.MontoReclamado)
            .Must(monto => decimal.Round(monto, 2) == monto)
            .WithMessage(MensajesValidacion.MONTO_MAXIMO_DOS_DECIMALES);
    }
}
