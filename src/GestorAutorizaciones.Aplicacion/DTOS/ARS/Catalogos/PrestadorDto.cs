namespace GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;

public record PrestadorDto(Guid Id, string NumeroPrestador, string Nombre, string CodigoTipoPrestador, bool Activo);
