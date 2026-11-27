namespace GestorAutorizaciones.Aplicacion.Utilidades;

public static class ValidadorRnc
{
    private const int LONGITUD_BASE = 8;
    private const int LONGITUD_TOTAL = 9;
    private const int MODULO = 11;
    private const int DIGITO_RESIDUO_CERO = 2;
    private const int DIGITO_RESIDUO_UNO = 1;
    private static readonly int[] PESOS = [7, 9, 8, 6, 5, 4, 3, 2];

    public static int CalcularDigitoVerificador(string base8)
    {
        if (!EsDigitosDeLongitud(base8, LONGITUD_BASE))
        {
            throw new ArgumentException($"La base del RNC debe tener exactamente {LONGITUD_BASE} digitos.", nameof(base8));
        }

        var suma = 0;
        for (var i = 0; i < LONGITUD_BASE; i++)
        {
            suma += (base8[i] - '0') * PESOS[i];
        }

        var residuo = suma % MODULO;
        return residuo switch
        {
            0 => DIGITO_RESIDUO_CERO,
            1 => DIGITO_RESIDUO_UNO,
            _ => MODULO - residuo
        };
    }

    public static bool EsValido(string rnc)
    {
        if (!EsDigitosDeLongitud(rnc, LONGITUD_TOTAL))
        {
            return false;
        }

        return CalcularDigitoVerificador(rnc[..LONGITUD_BASE]) == rnc[LONGITUD_BASE] - '0';
    }

    private static bool EsDigitosDeLongitud(string? valor, int longitud) =>
        valor is not null && valor.Length == longitud && valor.All(char.IsAsciiDigit);
}
