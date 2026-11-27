namespace GestorAutorizaciones.Aplicacion.Utilidades;

public static class ValidadorCedula
{
    private const int LONGITUD_BASE = 10;
    private const int LONGITUD_TOTAL = 11;
    private const int MODULO = 10;
    private const int RESTA_PRODUCTO = 9;
    private static readonly int[] PESOS = [1, 2, 1, 2, 1, 2, 1, 2, 1, 2];

    public static int CalcularDigitoVerificador(string base10)
    {
        if (!EsDigitosDeLongitud(base10, LONGITUD_BASE))
        {
            throw new ArgumentException($"La base de la cedula debe tener exactamente {LONGITUD_BASE} digitos.", nameof(base10));
        }

        var suma = 0;
        for (var i = 0; i < LONGITUD_BASE; i++)
        {
            var producto = (base10[i] - '0') * PESOS[i];
            if (producto > 9)
            {
                producto -= RESTA_PRODUCTO;
            }

            suma += producto;
        }

        return (MODULO - suma % MODULO) % MODULO;
    }

    public static bool EsValida(string cedula)
    {
        if (!EsDigitosDeLongitud(cedula, LONGITUD_TOTAL))
        {
            return false;
        }

        return CalcularDigitoVerificador(cedula[..LONGITUD_BASE]) == cedula[LONGITUD_BASE] - '0';
    }

    private static bool EsDigitosDeLongitud(string? valor, int longitud) =>
        valor is not null && valor.Length == longitud && valor.All(char.IsAsciiDigit);
}
