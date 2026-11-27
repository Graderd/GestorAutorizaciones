using System.Globalization;
using System.Text;

namespace GestorAutorizaciones.Seeders;

public static class ConversorMedicamentosCsv
{
    private const char SEPARADOR = ';';
    private const char COMILLA = '"';
    private const int COLUMNA_NOMBRE = 4;
    private const int COLUMNA_TIPO = 15;
    private const string TIPO_MEDICAMENTOS = "MEDICAMENTOS";
    private const string NO_DISPONIBLE = "N/D";
    private const int LONGITUD_MAXIMA = 150;
    private const int TAMANIO_LOTE = 1000;

    public static IReadOnlyList<string> LeerNombres(TextReader lector)
    {
        var vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var nombres = new List<string>();
        var primera = true;

        foreach (var fila in LeerFilas(lector))
        {
            if (primera)
            {
                primera = false;
                continue;
            }

            if (fila.Count <= COLUMNA_TIPO || !string.Equals(fila[COLUMNA_TIPO].Trim(), TIPO_MEDICAMENTOS, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var nombre = Normalizar(fila[COLUMNA_NOMBRE]);
            if (nombre.Length == 0 || nombre == NO_DISPONIBLE || nombre.Length > LONGITUD_MAXIMA)
            {
                continue;
            }

            if (vistos.Add(nombre))
            {
                nombres.Add(nombre);
            }
        }

        nombres.Sort(StringComparer.Ordinal);
        return nombres;
    }

    public static string GenerarScript(IReadOnlyList<string> nombres)
    {
        var script = new StringBuilder();
        script.AppendLine("/* =============================================================================");
        script.AppendLine("   Seeder: ARS.Servicios (medicamentos)");
        script.AppendLine("   - Requiere haber ejecutado antes: 02_Tipos/05_TiposServicios.sql");
        script.AppendLine("   - Generado por: seeders convertir-medicamentos <csv> <salida.sql>");
        script.AppendLine("   - Script para SQL Server, ejecutable por ADO.NET (sin GO).");
        script.AppendLine("   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.");
        script.AppendLine("   ============================================================================= */");

        for (var inicio = 0; inicio < nombres.Count; inicio += TAMANIO_LOTE)
        {
            var fin = Math.Min(inicio + TAMANIO_LOTE, nombres.Count);
            script.AppendLine();
            script.AppendLine("INSERT INTO [ARS].[Servicios] (Codigo, Descripcion, IdTipoServicio, CreadoPor, FechaCreacion, Activo)");
            script.AppendLine("SELECT v.Codigo, v.Descripcion, ts.Id, N'Sistema', SYSUTCDATETIME(), 1");
            script.AppendLine("FROM (VALUES");
            for (var indice = inicio; indice < fin; indice++)
            {
                var separador = indice < fin - 1 ? "," : string.Empty;
                script.AppendLine(CultureInfo.InvariantCulture, $"    (N'MED-{indice + 1:D6}', N'{nombres[indice].Replace("'", "''")}'){separador}");
            }
            script.AppendLine(") AS v (Codigo, Descripcion)");
            script.AppendLine("INNER JOIN [ARS].[TiposServicios] AS ts ON ts.Codigo = N'MEDICAMENTO'");
            script.AppendLine("WHERE NOT EXISTS (SELECT 1 FROM [ARS].[Servicios] AS s WHERE s.Codigo = v.Codigo);");
        }

        return script.ToString();
    }

    private static string Normalizar(string texto)
    {
        var limpio = texto.Replace(COMILLA.ToString(), string.Empty);
        var palabras = limpio.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', palabras).ToUpperInvariant();
    }

    private static IEnumerable<List<string>> LeerFilas(TextReader lector)
    {
        var fila = new List<string>();
        var campo = new StringBuilder();
        var entreComillas = false;
        var inicioCampo = true;
        int caracter;

        while ((caracter = lector.Read()) != -1)
        {
            var actual = (char)caracter;
            if (entreComillas)
            {
                if (actual == COMILLA)
                {
                    if (lector.Peek() == COMILLA)
                    {
                        lector.Read();
                        campo.Append(COMILLA);
                    }
                    else
                    {
                        entreComillas = false;
                    }
                }
                else
                {
                    campo.Append(actual);
                }
                continue;
            }

            if (actual == COMILLA && inicioCampo)
            {
                entreComillas = true;
                inicioCampo = false;
            }
            else if (actual == SEPARADOR)
            {
                fila.Add(campo.ToString());
                campo.Clear();
                inicioCampo = true;
            }
            else if (actual == '\n')
            {
                fila.Add(campo.ToString());
                campo.Clear();
                inicioCampo = true;
                yield return fila;
                fila = [];
            }
            else if (actual != '\r')
            {
                campo.Append(actual);
                inicioCampo = false;
            }
        }

        if (campo.Length > 0 || fila.Count > 0)
        {
            fila.Add(campo.ToString());
            yield return fila;
        }
    }
}
