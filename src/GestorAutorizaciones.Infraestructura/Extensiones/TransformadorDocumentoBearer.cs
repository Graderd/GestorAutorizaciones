using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public sealed class TransformadorDocumentoBearer : IOpenApiDocumentTransformer
{
    public const string ESQUEMA = "Bearer";

    [SuppressMessage("Naming", "CA1725:Parameter names should match base declaration", Justification = "Identificadores en espanol por convencion del proyecto")]
    public Task TransformAsync(OpenApiDocument documento, OpenApiDocumentTransformerContext contexto, CancellationToken cancelacion)
    {
        documento.Info.Title = "GestorAutorizaciones API";
        documento.Info.Version = "v1";
        documento.Components ??= new OpenApiComponents();
        documento.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        documento.Components.SecuritySchemes[ESQUEMA] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Token JWT obtenido en /api/v1/autenticacion/iniciar-sesion"
        };
        documento.Security ??= [];
        documento.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(ESQUEMA, documento)] = []
        });

        return Task.CompletedTask;
    }
}
