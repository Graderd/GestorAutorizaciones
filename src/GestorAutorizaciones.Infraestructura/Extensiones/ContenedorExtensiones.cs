using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Hubs;
using GestorAutorizaciones.Infraestructura.Interceptores;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public static class ContenedorExtensiones
{
    public const string CLAVE_DOCUMENTACION = "Documentacion:Habilitada";

    public static IServiceCollection AgregarInfraestructura<TServicioAutenticacion>(this IServiceCollection servicios, IConfiguration configuracion)
        where TServicioAutenticacion : class, IServicioAutenticacion
    {
        servicios
            .AgregarPersistencia(configuracion)
            .AgregarAuditoriaMongo(configuracion)
            .AgregarRepositorios()
            .AgregarServicios<TServicioAutenticacion>()
            .AgregarCacheDistribuida(configuracion)
            .AgregarValidaciones()
            .AgregarMensajeria(configuracion)
            .AgregarObservabilidad(configuracion);
        servicios.AgregarSeguridad(configuracion);
        servicios.AddOpenApi(opciones =>
        {
            opciones.AddDocumentTransformer<TransformadorDocumentoBearer>();
            opciones.AddOperationTransformer<TransformadorOperacionEncabezados>();
        });

        return servicios;
    }

    public static WebApplication UsarInfraestructura(this WebApplication aplicacion)
    {
        aplicacion.UseForwardedHeaders();
        aplicacion.UseMiddleware<InterceptorTraficoHttp>();
        aplicacion.UseMiddleware<InterceptorExcepciones>();
        aplicacion.UseStatusCodePages(contexto => ConstructorRespuestasError.EscribirPorCodigoAsync(contexto.HttpContext));
        if (aplicacion.Environment.IsDevelopment() || aplicacion.Configuration.GetValue<bool>(CLAVE_DOCUMENTACION))
        {
            aplicacion.MapOpenApi().AllowAnonymous();
            aplicacion.MapScalarApiReference().AllowAnonymous();
        }

        aplicacion.UseRateLimiter();
        aplicacion.UseAuthentication();
        aplicacion.UseAuthorization();
        aplicacion.UsarSalud();
        aplicacion.MapHub<HubAutorizaciones>(HubAutorizaciones.RUTA);

        return aplicacion;
    }
}
