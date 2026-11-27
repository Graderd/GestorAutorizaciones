namespace GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;

public record AutorizacionListadoDto(
    Guid Id,
    string NumeroAutorizacion,
    DateTime FechaAutorizacion,
    string NumeroAfiliado,
    string NombreAfiliado,
    string NumeroPrestador,
    string NombrePrestador,
    decimal MontoReclamadoTotal,
    decimal MontoArsTotal,
    decimal MontoAfiliadoTotal,
    bool Activo);
