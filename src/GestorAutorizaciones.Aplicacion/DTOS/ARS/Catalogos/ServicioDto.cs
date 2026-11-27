namespace GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;

public record ServicioDto(Guid Id, string Codigo, string Descripcion, string CodigoTipoServicio, bool Activo);
