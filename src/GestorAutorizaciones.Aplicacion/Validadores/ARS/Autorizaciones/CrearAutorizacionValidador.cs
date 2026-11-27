using FluentValidation;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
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
        Include(new DetallesSolicitudValidador());
    }
}
