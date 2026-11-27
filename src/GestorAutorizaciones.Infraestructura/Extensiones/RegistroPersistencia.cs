using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class RegistroPersistencia
{
    public const string NOMBRE_CADENA_CONEXION = "BaseDatos";

    public static IServiceCollection AgregarPersistencia(this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.TryAddSingleton(TimeProvider.System);
        servicios.AddHybridCache();
        servicios.AddDbContextFactory<ContextoAplicacion>(opciones =>
        {
            var cadena = configuracion.GetConnectionString(NOMBRE_CADENA_CONEXION);
            if (string.IsNullOrWhiteSpace(cadena))
            {
                throw new InvalidOperationException($"Falta la cadena de conexion '{NOMBRE_CADENA_CONEXION}'.");
            }

            opciones.UseSqlServer(cadena, sql => sql.EnableRetryOnFailure(5));
        }, ServiceLifetime.Scoped);

        return servicios;
    }
}
