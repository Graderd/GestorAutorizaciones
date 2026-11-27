using FluentValidation;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Aplicacion.Validadores.ARS.Autorizaciones;

public class ActualizarAutorizacionValidador : AbstractValidator<ActualizarAutorizacionComando>
{
    public ActualizarAutorizacionValidador()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage(MensajesValidacion.AUTORIZACION_REQUERIDA);
        RuleFor(x => x.IdPrestador).NotEmpty().WithMessage(MensajesValidacion.PRESTADOR_REQUERIDO);
        RuleFor(x => x.IdIntermediario).NotEmpty().WithMessage(MensajesValidacion.INTERMEDIARIO_REQUERIDO);
        RuleFor(x => x.VersionFila).NotEmpty().WithMessage(MensajesValidacion.VERSION_REQUERIDA);
        Include(new DetallesSolicitudValidador());
    }
}
