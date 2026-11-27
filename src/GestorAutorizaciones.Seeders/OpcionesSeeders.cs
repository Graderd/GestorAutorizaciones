using System.Globalization;

namespace GestorAutorizaciones.Seeders;

public sealed class OpcionesSeeders
{
    private const decimal ESCALA_POR_DEFECTO = 0.01m;

    public string Comando { get; private init; } = string.Empty;
    public string[] Argumentos { get; private init; } = [];
    public decimal Escala { get; private init; } = ESCALA_POR_DEFECTO;
    public string CadenaConexion { get; private init; } = string.Empty;
    public bool RecuperacionSimple { get; private init; }
    public string CarpetaSeeders { get; private init; } = Path.Combine(AppContext.BaseDirectory, "Seeders");

    public static OpcionesSeeders? Interpretar(string[] args)
    {
        if (args.Length == 0)
        {
            return null;
        }

        var escala = ESCALA_POR_DEFECTO;
        var variableEscala = Environment.GetEnvironmentVariable("ESCALA_DATOS");
        if (!string.IsNullOrWhiteSpace(variableEscala) && !TryInterpretarEscala(variableEscala, out escala))
        {
            return null;
        }

        var carpeta = Path.Combine(AppContext.BaseDirectory, "Seeders");
        var posicionales = new List<string>();
        for (var indice = 1; indice < args.Length; indice++)
        {
            if (args[indice] == "--escala" && indice + 1 < args.Length)
            {
                if (!TryInterpretarEscala(args[++indice], out escala))
                {
                    return null;
                }
            }
            else if (args[indice] == "--carpeta" && indice + 1 < args.Length)
            {
                carpeta = args[++indice];
            }
            else
            {
                posicionales.Add(args[indice]);
            }
        }

        return new OpcionesSeeders
        {
            Comando = args[0],
            Argumentos = [.. posicionales],
            Escala = escala,
            CadenaConexion = Environment.GetEnvironmentVariable("ConnectionStrings__BaseDatos") ?? string.Empty,
            CarpetaSeeders = carpeta,
            RecuperacionSimple = string.Equals(Environment.GetEnvironmentVariable("SEEDERS_RECUPERACION_SIMPLE"), "true", StringComparison.OrdinalIgnoreCase)
        };
    }

    private static bool TryInterpretarEscala(string texto, out decimal escala)
    {
        return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out escala) && escala > 0;
    }
}
