namespace GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;

public record AfiliadoDto(
    Guid Id,
    string NumeroAfiliado,
    string NumeroDocumento,
    string NombreCompleto,
    string CodigoTipoAfiliado,
    Guid IdContratante,
    bool Activo);
