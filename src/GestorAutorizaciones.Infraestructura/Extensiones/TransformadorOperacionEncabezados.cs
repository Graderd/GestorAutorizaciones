using System.Diagnostics.CodeAnalysis;
using GestorAutorizaciones.Infraestructura.Filtros;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public sealed class TransformadorOperacionEncabezados : IOpenApiOperationTransformer
{
    [SuppressMessage("Naming", "CA1725:Parameter names should match base declaration", Justification = "Identificadores en espanol por convencion del proyecto")]
    public Task TransformAsync(OpenApiOperation operacion, OpenApiOperationTransformerContext contexto, CancellationToken cancelacion)
    {
        var encabezados = contexto.Description.ActionDescriptor.EndpointMetadata.OfType<EncabezadoRequeridoAttribute>();
        foreach (var encabezado in encabezados)
        {
            operacion.Parameters ??= [];
            operacion.Parameters.Add(new OpenApiParameter
            {
                Name = encabezado.Nombre,
                In = ParameterLocation.Header,
                Required = true,
                Description = encabezado.Descripcion,
                Schema = new OpenApiSchema { Type = JsonSchemaType.String, Format = encabezado.Formato }
            });
        }

        return Task.CompletedTask;
    }
}
