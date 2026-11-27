using FluentValidation;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Aplicacion.Validadores.ARS.Autorizaciones;

public class CrearAutorizacionValidador : AbstractValidator<CrearAutorizacionComando>
{
    public CrearAutorizacionValidador()
    {
        RuleFor(x => x.IdAfiliado).NotEmpty().WithMessage(MensajesValidacion.AFILIADO_REQUERIDO);
        RuleFor(x => x.IdPrestador).NotEmpty().WithMessage(MensajesValidacion.PRESTADOR_REQUERIDO);
        RuleFor(x => x.IdIntermediario).NotEmpty().WithMessage(MensajesValidacion.INTERMEDIARIO_REQUERIDO);
        RuleFor(x => x.ClaveIdempotencia).NotEmpty().WithMessage(MensajesValidacion.CLAVE_IDEMPOTENCIA_REQUERIDA);
        RuleFor(x => x.Detalles)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(MensajesValidacion.AUTORIZACION_SIN_DETALLES)
            .Must(detalles => detalles.Count <= LimitesNegocio.MAXIMO_DETALLES).WithMessage(MensajesValidacion.DETALLES_EXCEDEN_MAXIMO)
            .Must(SinServiciosRepetidos).WithMessage(MensajesValidacion.SERVICIO_REPETIDO);
        RuleForEach(x => x.Detalles).SetValidator(new DetalleSolicitudValidador());
    }

    private static bool SinServiciosRepetidos(List<DetalleSolicitudDto> detalles)
    {
        return detalles.Select(d => d.IdServicio).Distinct().Count() == detalles.Count;
    }
}
