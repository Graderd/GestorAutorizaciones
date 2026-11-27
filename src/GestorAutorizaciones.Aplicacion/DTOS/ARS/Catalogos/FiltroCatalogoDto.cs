using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;

public record FiltroCatalogoDto(
    string? Texto = null,
    int IndicePagina = 1,
    int TamanioPagina = LimitesNegocio.TAMANIO_PAGINA_POR_DEFECTO);
