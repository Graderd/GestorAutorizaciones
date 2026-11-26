namespace GestorAutorizaciones.Dominio.Entidades.Comun;

public abstract class EntidadBase<TId>
{
    public TId Id { get; set; } = default!;
}
