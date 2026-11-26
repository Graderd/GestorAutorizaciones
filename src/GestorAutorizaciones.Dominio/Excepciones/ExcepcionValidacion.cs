namespace GestorAutorizaciones.Dominio.Excepciones;

public class ExcepcionValidacion : Exception
{
    public const string CLAVE_GENERAL = "General";

    public IReadOnlyDictionary<string, string[]> Errores { get; }

    public ExcepcionValidacion(string mensaje) : base(mensaje)
    {
        Errores = new Dictionary<string, string[]> { [CLAVE_GENERAL] = [mensaje] };
    }

    public ExcepcionValidacion(IDictionary<string, string[]> errores) : base("Se encontraron errores de validacion.")
    {
        Errores = new Dictionary<string, string[]>(errores);
    }
}
