using FluentValidation;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Aplicacion.Validadores.ARS.Autorizaciones;

public class InactivarAutorizacionValidador : AbstractValidator<InactivarAutorizacionComando>
{
    public InactivarAutorizacionValidador()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage(MensajesValidacion.AUTORIZACION_REQUERIDA);
        RuleFor(x => x.VersionFila).NotEmpty().WithMessage(MensajesValidacion.VERSION_REQUERIDA);
        RuleFor(x => x.Motivo)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(MensajesValidacion.MOTIVO_INACTIVACION_REQUERIDO)
            .MaximumLength(LimitesNegocio.LONGITUD_MAXIMA_MOTIVO).WithMessage(MensajesValidacion.MOTIVO_EXCEDE_MAXIMO);
    }
}
