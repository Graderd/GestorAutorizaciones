using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.API.Modelos;

public class ListarAutorizacionesSolicitud
{
    public string? NumeroAutorizacion { get; set; }
    public Guid? IdAfiliado { get; set; }
    public string? NumeroAfiliado { get; set; }
    public string? NumeroDocumentoAfiliado { get; set; }
    public Guid? IdPrestador { get; set; }
    public Guid? IdIntermediario { get; set; }
    public Guid? IdContratante { get; set; }
    public Guid? IdTipoServicio { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public bool? Activo { get; set; }
    public string? Cursor { get; set; }
    public int TamanioPagina { get; set; } = LimitesNegocio.TAMANIO_PAGINA_POR_DEFECTO;

    public FiltroAutorizacionesDto ConvertirAFiltro() => new(
        NumeroAutorizacion,
        IdAfiliado,
        NumeroAfiliado,
        NumeroDocumentoAfiliado,
        IdPrestador,
        IdIntermediario,
        IdContratante,
        IdTipoServicio,
        FechaDesde,
        FechaHasta,
        Activo,
        Cursor,
        TamanioPagina);
}
