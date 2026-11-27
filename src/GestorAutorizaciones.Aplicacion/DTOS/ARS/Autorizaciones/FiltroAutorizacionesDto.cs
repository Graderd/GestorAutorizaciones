using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;

public record FiltroAutorizacionesDto(
    string? NumeroAutorizacion = null,
    Guid? IdAfiliado = null,
    string? NumeroAfiliado = null,
    string? NumeroDocumentoAfiliado = null,
    Guid? IdPrestador = null,
    Guid? IdIntermediario = null,
    Guid? IdContratante = null,
    Guid? IdTipoServicio = null,
    DateTime? FechaDesde = null,
    DateTime? FechaHasta = null,
    bool? Activo = null,
    string? Cursor = null,
    int TamanioPagina = LimitesNegocio.TAMANIO_PAGINA_POR_DEFECTO);
