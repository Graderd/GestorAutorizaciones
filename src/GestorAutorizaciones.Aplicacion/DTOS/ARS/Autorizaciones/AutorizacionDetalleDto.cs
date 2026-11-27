namespace GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;

public record AutorizacionDetalleDto(
    Guid Id,
    Guid IdServicio,
    string CodigoServicio,
    string DescripcionServicio,
    string CodigoTipoServicio,
    decimal MontoReclamado,
    decimal PorcentajeCobertura,
    decimal MontoArs,
    decimal MontoAfiliado);
