using ConsultaExterna.Api.Application.Interfaces;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ConsultaExterna.Api.Salud;

/// <summary>La API está sana solo si alcanza la principal y la réplica.</summary>
public sealed class VerificacionBaseDatos(IConexionesBaseDatos conexiones) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        await using var escritura = await conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var lectura = await conexiones.AbrirLecturaAsync(cancellationToken);
        return HealthCheckResult.Healthy();
    }
}
