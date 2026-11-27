namespace GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;

public record RespuestaApiBase<T>(
    T? Datos,
    int CodigoStatus,
    string? Mensaje,
    IReadOnlyDictionary<string, string[]>? Errores,
    string? TraceId);
