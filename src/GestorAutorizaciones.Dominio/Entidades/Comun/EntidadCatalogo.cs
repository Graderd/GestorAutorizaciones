namespace GestorAutorizaciones.Dominio.Entidades.Comun;

public abstract class EntidadCatalogo : EntidadBase<Guid>
{
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
}
