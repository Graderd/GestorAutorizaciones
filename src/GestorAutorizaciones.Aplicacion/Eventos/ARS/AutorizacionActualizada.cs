namespace GestorAutorizaciones.Aplicacion.Eventos.ARS;

public record AutorizacionActualizada(
    Guid IdAutorizacion,
    string NumeroAutorizacion,
    Guid IdAfiliado,
    Guid IdPrestador,
    Guid IdContratante,
    decimal MontoReclamadoTotal,
    decimal MontoArsTotal,
    decimal MontoAfiliadoTotal,
    bool Activo,
    DateTime FechaUtc,
    string Usuario);
