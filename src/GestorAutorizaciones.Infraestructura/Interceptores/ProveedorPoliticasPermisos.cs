using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace GestorAutorizaciones.Infraestructura.Interceptores;

public class ProveedorPoliticasPermisos(IOptions<AuthorizationOptions> opciones) : IAuthorizationPolicyProvider
{
    private const char SEPARADOR_PERMISO = '.';

    private readonly DefaultAuthorizationPolicyProvider _predeterminado = new(opciones);

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => _predeterminado.GetDefaultPolicyAsync();

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => _predeterminado.GetFallbackPolicyAsync();

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!policyName.Contains(SEPARADOR_PERMISO))
        {
            return _predeterminado.GetPolicyAsync(policyName);
        }

        var politica = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new RequisitoPermiso(policyName))
            .Build();
        return Task.FromResult<AuthorizationPolicy?>(politica);
    }
}
