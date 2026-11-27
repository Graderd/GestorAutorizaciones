using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace GestorAutorizaciones.Infraestructura.Extensiones;

public sealed class TransformadorDocumentoBearer : IOpenApiDocumentTransformer
{
    public const string ESQUEMA = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Info.Title = "GestorAutorizaciones API";
        document.Info.Version = "v1";
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[ESQUEMA] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Token JWT obtenido en /api/v1/autenticacion/iniciar-sesion"
        };
        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(ESQUEMA, document)] = []
        });

        return Task.CompletedTask;
    }
}
