using FluentValidation;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;
using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Aplicacion.Validadores.ARS.Catalogos;

public class FiltroCatalogoValidador<TConsulta> : AbstractValidator<TConsulta> where TConsulta : IConFiltroCatalogo
{
    public FiltroCatalogoValidador()
    {
        RuleFor(x => x.Filtro.IndicePagina)
            .InclusiveBetween(1, LimitesNegocio.INDICE_PAGINA_MAXIMO)
            .WithMessage(MensajesValidacion.INDICE_PAGINA_INVALIDO)
            .OverridePropertyName("IndicePagina");
        RuleFor(x => x.Filtro.TamanioPagina)
            .InclusiveBetween(1, LimitesNegocio.TAMANIO_PAGINA_MAXIMO)
            .WithMessage(MensajesValidacion.TAMANIO_PAGINA_INVALIDO)
            .OverridePropertyName("TamanioPagina");
        RuleFor(x => x.Filtro.Texto)
            .MaximumLength(LimitesNegocio.LONGITUD_MAXIMA_TEXTO_CATALOGO)
            .WithMessage(MensajesValidacion.TEXTO_CATALOGO_EXCEDE_MAXIMO)
            .OverridePropertyName("Texto");
    }
}
