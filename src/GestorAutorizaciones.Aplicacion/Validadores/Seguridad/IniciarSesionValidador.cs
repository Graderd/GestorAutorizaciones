using FluentValidation;
using GestorAutorizaciones.Aplicacion.CQRS.Seguridad.Autenticacion.Comandos;
using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Aplicacion.Validadores.Seguridad;

public class IniciarSesionValidador : AbstractValidator<IniciarSesionComando>
{
    public IniciarSesionValidador()
    {
        RuleFor(x => x.NombreUsuario)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(MensajesValidacion.NOMBRE_USUARIO_REQUERIDO)
            .MaximumLength(LimitesNegocio.LONGITUD_MAXIMA_CREDENCIAL).WithMessage(MensajesValidacion.CREDENCIALES_EXCEDEN_MAXIMO);
        RuleFor(x => x.Contrasenia)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(MensajesValidacion.CONTRASENIA_REQUERIDA)
            .MaximumLength(LimitesNegocio.LONGITUD_MAXIMA_CREDENCIAL).WithMessage(MensajesValidacion.CREDENCIALES_EXCEDEN_MAXIMO);
    }
}
