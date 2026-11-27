namespace GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;

public record AutorizacionDto(
    Guid Id,
    string NumeroAutorizacion,
    Guid IdAfiliado,
    string NumeroAfiliado,
    string NombreAfiliado,
    Guid IdPrestador,
    string NombrePrestador,
    Guid IdIntermediario,
    Guid IdContratante,
    DateTime FechaAutorizacion,
    decimal MontoReclamadoTotal,
    decimal MontoArsTotal,
    decimal MontoAfiliadoTotal,
    bool Activo,
    string? MotivoInactivacion,
    DateTime? FechaInactivacion,
    string Version,
    List<AutorizacionDetalleDto> Detalles);
