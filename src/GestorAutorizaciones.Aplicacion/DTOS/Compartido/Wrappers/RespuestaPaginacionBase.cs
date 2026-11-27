namespace GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;

public record RespuestaPaginacionBase<T>(
    List<T> Elementos,
    int TamanioPagina,
    string? CursorSiguiente,
    bool TieneMas,
    int? IndicePagina,
    long? TotalElementos);
