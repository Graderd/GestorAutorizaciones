using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Seguridad;

public class HistorialSeeder : EntidadBase<Guid>
{
    public string NombreArchivo { get; set; } = string.Empty;
    public DateTime FechaEjecucion { get; set; }
}
