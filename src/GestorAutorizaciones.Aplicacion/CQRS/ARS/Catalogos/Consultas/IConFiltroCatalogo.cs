using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;

public interface IConFiltroCatalogo
{
    FiltroCatalogoDto Filtro { get; }
}
