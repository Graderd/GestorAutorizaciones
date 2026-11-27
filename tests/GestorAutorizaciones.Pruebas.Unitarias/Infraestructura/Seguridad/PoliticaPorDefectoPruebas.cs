using GestorAutorizaciones.Infraestructura.Extensiones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura.Seguridad;

public class PoliticaPorDefectoPruebas
{
    [Fact]
    public void Endpoint_sin_Authorize_exige_usuario_autenticado()
    {
        var configuracion = new ConfigurationBuilder().AddInMemoryCollection().Build();
        var servicios = new ServiceCollection();
        servicios.AddLogging();
        servicios.AgregarSeguridad(configuracion);
        using var proveedor = servicios.BuildServiceProvider();

        var politica = proveedor.GetRequiredService<IOptions<AuthorizationOptions>>().Value.FallbackPolicy;

        politica.ShouldNotBeNull();
        politica.Requirements.ShouldContain(r => r is DenyAnonymousAuthorizationRequirement);
    }
}
