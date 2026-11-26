using GestorAutorizaciones.Seeders;
using Microsoft.Extensions.Logging;

const int CODIGO_EXITO = 0;
const int CODIGO_FALLO = 1;
const int CODIGO_NO_IMPLEMENTADO = 2;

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
            await new EjecutorSeeders(opciones.CadenaConexion, opciones.CarpetaSeeders, opciones.Escala, logger).EjecutarAsync();
            return CODIGO_EXITO;
        }
        catch (Exception excepcion)
        {
            RegistroSeeders.EjecucionFallida(logger, excepcion);
            return CODIGO_FALLO;
        }
    case "convertir-medicamentos":
    case "generar-hash":
        RegistroSeeders.NoImplementado(logger);
        return CODIGO_NO_IMPLEMENTADO;
    default:
        RegistroSeeders.ComandoDesconocido(logger, opciones.Comando);
        return CODIGO_FALLO;
}
