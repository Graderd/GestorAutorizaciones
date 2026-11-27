namespace GestorAutorizaciones.Infraestructura.Interceptores;

public static class NormalizadorClavesErrores
{
    private const string PREFIJO_RUTA_JSON = "$.";
    private const string RAIZ_JSON = "$";
    private const string CLAVE_GENERAL = "general";
    private const char SEPARADOR_RUTA = '.';
    private const char SEPARADOR_ENCABEZADO = '-';

    public static Dictionary<string, string[]> Normalizar(IEnumerable<KeyValuePair<string, string[]>> errores)
    {
        return errores
            .GroupBy(entrada => NormalizarClave(entrada.Key), StringComparer.Ordinal)
            .ToDictionary(
                grupo => grupo.Key,
                grupo => grupo.SelectMany(entrada => entrada.Value).Distinct(StringComparer.Ordinal).ToArray(),
                StringComparer.Ordinal);
    }

    public static string NormalizarClave(string clave)
    {
        if (string.IsNullOrWhiteSpace(clave) || clave == RAIZ_JSON)
        {
            return CLAVE_GENERAL;
        }

        if (clave.Contains(SEPARADOR_ENCABEZADO, StringComparison.Ordinal))
        {
            return clave;
        }

        var ruta = clave.StartsWith(PREFIJO_RUTA_JSON, StringComparison.Ordinal) ? clave[PREFIJO_RUTA_JSON.Length..] : clave;
        var segmentos = ruta.Split(SEPARADOR_RUTA);
        for (var indice = 0; indice < segmentos.Length; indice++)
        {
            var segmento = segmentos[indice];
            if (segmento.Length > 0 && char.IsUpper(segmento[0]))
            {
                segmentos[indice] = string.Concat(char.ToLowerInvariant(segmento[0]).ToString(), segmento[1..]);
            }
        }

        return string.Join(SEPARADOR_RUTA, segmentos);
    }
}
