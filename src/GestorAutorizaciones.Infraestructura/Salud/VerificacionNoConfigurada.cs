using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace GestorAutorizaciones.Infraestructura.Salud;

public sealed class VerificacionNoConfigurada : IHealthCheck
{
    public const string DESCRIPCION = "No configurado";

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(HealthCheckResult.Healthy(DESCRIPCION));
    }
}
