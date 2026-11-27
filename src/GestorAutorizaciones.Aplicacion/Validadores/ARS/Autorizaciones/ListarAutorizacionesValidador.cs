using FluentValidation;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Consultas;
using GestorAutorizaciones.Aplicacion.Utilidades;
using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Aplicacion.Validadores.ARS.Autorizaciones;

public class ListarAutorizacionesValidador : AbstractValidator<ListarAutorizacionesConsulta>
{
    public ListarAutorizacionesValidador()
    {
        RuleFor(x => x.Filtro.Cursor)
            .Must(c => CodificadorCursor.IntentarDecodificar(c!, out _, out _))
            .When(x => !string.IsNullOrEmpty(x.Filtro.Cursor))
            .WithMessage(MensajesValidacion.CURSOR_INVALIDO)
            .OverridePropertyName("Cursor");
        RuleFor(x => x.Filtro.NumeroAutorizacion)
            .MaximumLength(20)
            .WithMessage(MensajesValidacion.NUMERO_AUTORIZACION_EXCEDE_MAXIMO)
            .OverridePropertyName("NumeroAutorizacion");
        RuleFor(x => x.Filtro.NumeroAfiliado)
            .MaximumLength(20)
            .WithMessage(MensajesValidacion.NUMERO_AFILIADO_EXCEDE_MAXIMO)
            .OverridePropertyName("NumeroAfiliado");
        RuleFor(x => x.Filtro.NumeroDocumentoAfiliado)
            .Must(d => d!.Length == 11 && d.All(char.IsAsciiDigit))
            .When(x => x.Filtro.NumeroDocumentoAfiliado is not null)
            .WithMessage(MensajesValidacion.DOCUMENTO_AFILIADO_INVALIDO)
            .OverridePropertyName("NumeroDocumentoAfiliado");
        RuleFor(x => x.Filtro.FechaDesde)
            .Must((x, desde) => desde <= x.Filtro.FechaHasta)
            .When(x => x.Filtro.FechaDesde is not null && x.Filtro.FechaHasta is not null)
            .WithMessage(MensajesValidacion.RANGO_FECHAS_INVALIDO)
            .OverridePropertyName("FechaDesde");
        RuleFor(x => x.Filtro.TamanioPagina)
            .InclusiveBetween(1, LimitesNegocio.TAMANIO_PAGINA_MAXIMO)
            .WithMessage(MensajesValidacion.TAMANIO_PAGINA_INVALIDO)
            .OverridePropertyName("TamanioPagina");
    }
}
