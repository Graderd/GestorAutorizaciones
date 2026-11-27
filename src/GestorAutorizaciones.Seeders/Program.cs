using System.Text;
using GestorAutorizaciones.Seeders;
using Microsoft.Extensions.Logging;

const int CODIGO_EXITO = 0;
const int CODIGO_FALLO = 1;

using var fabrica = LoggerFactory.Create(constructor => constructor.AddSimpleConsole());
var logger = fabrica.CreateLogger("Seeders");

var opciones = OpcionesSeeders.Interpretar(args);
if (opciones is null)
{
    RegistroSeeders.Uso(logger);
    return CODIGO_FALLO;
}

switch (opciones.Comando)
{
    case "ejecutar":
        if (string.IsNullOrWhiteSpace(opciones.CadenaConexion))
        {
            RegistroSeeders.FaltaCadenaConexion(logger);
            return CODIGO_FALLO;
        }

        try
        {
            await new EjecutorSeeders(opciones.CadenaConexion, opciones.CarpetaSeeders, opciones.Escala, logger, opciones.RecuperacionSimple).EjecutarAsync();
            return CODIGO_EXITO;
        }
        catch (Exception excepcion)
        {
            RegistroSeeders.EjecucionFallida(logger, excepcion);
            return CODIGO_FALLO;
        }
    case "convertir-medicamentos":
        if (opciones.Argumentos.Length != 2)
        {
            RegistroSeeders.Uso(logger);
            return CODIGO_FALLO;
        }

        try
        {
            using var lector = new StreamReader(opciones.Argumentos[0], Encoding.Latin1);
            var nombres = ConversorMedicamentosCsv.LeerNombres(lector);
            await File.WriteAllTextAsync(opciones.Argumentos[1], ConversorMedicamentosCsv.GenerarScript(nombres), new UTF8Encoding(false));
            RegistroSeeders.MedicamentosConvertidos(logger, nombres.Count, opciones.Argumentos[1]);
            return CODIGO_EXITO;
        }
        catch (Exception excepcion)
        {
            RegistroSeeders.ConversionFallida(logger, excepcion);
            return CODIGO_FALLO;
        }
    case "generar-hash":
        if (opciones.Argumentos.Length != 1)
        {
            RegistroSeeders.Uso(logger);
            return CODIGO_FALLO;
        }

        Console.WriteLine(GeneradorHashContrasenia.Generar(opciones.Argumentos[0]));
        return CODIGO_EXITO;
    default:
        RegistroSeeders.ComandoDesconocido(logger, opciones.Comando);
        return CODIGO_FALLO;
}
