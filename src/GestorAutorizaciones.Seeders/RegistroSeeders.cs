using Microsoft.Extensions.Logging;

namespace GestorAutorizaciones.Seeders;

public static partial class RegistroSeeders
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Seeder omitido porque ya fue ejecutado: {Archivo}")]
    public static partial void SeederOmitido(ILogger logger, string archivo);

    [LoggerMessage(Level = LogLevel.Information, Message = "Ejecutando seeder {Archivo}")]
    public static partial void SeederEjecutando(ILogger logger, string archivo);

    [LoggerMessage(Level = LogLevel.Error, Message = "Fallo el seeder {Archivo}; se revirtieron sus cambios")]
    public static partial void SeederFallido(ILogger logger, string archivo);

    [LoggerMessage(Level = LogLevel.Error, Message = "Uso: seeders ejecutar [--escala 0.01] | convertir-medicamentos <csv> <salida.sql> | generar-hash <contrasenia>")]
    public static partial void Uso(ILogger logger);

    [LoggerMessage(Level = LogLevel.Error, Message = "Falta la variable de entorno ConnectionStrings__BaseDatos")]
    public static partial void FaltaCadenaConexion(ILogger logger);

    [LoggerMessage(Level = LogLevel.Error, Message = "La ejecucion de seeders fallo")]
    public static partial void EjecucionFallida(ILogger logger, Exception excepcion);

    [LoggerMessage(Level = LogLevel.Information, Message = "Se convirtieron {Cantidad} medicamentos en {Archivo}")]
    public static partial void MedicamentosConvertidos(ILogger logger, int cantidad, string archivo);

    [LoggerMessage(Level = LogLevel.Error, Message = "La conversion de medicamentos fallo")]
    public static partial void ConversionFallida(ILogger logger, Exception excepcion);

    [LoggerMessage(Level = LogLevel.Warning, Message = "No implementado")]
    public static partial void NoImplementado(ILogger logger);

    [LoggerMessage(Level = LogLevel.Error, Message = "Comando desconocido: {Comando}")]
    public static partial void ComandoDesconocido(ILogger logger, string comando);
}
