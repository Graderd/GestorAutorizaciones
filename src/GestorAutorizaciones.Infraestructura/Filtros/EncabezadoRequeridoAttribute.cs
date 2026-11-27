namespace GestorAutorizaciones.Infraestructura.Filtros;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class EncabezadoRequeridoAttribute(string nombre, string descripcion, string? formato = null) : Attribute
{
    public string Nombre { get; } = nombre;
    public string Descripcion { get; } = descripcion;
    public string? Formato { get; } = formato;
}
