using Logistics.Infrastructure.Persistence.Context;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Logistics.Api.Extensions;

/// <summary>
/// Sonda de salud que verifica conectividad activa con la base de datos MySQL.
/// </summary>
public sealed class VerificacionSaludMySql : IHealthCheck
{
    private readonly LogisticsDbContext _contexto;

    /// <summary>
    /// Inicializa la sonda con el contexto de base de datos.
    /// </summary>
    public VerificacionSaludMySql(LogisticsDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        bool conectado = await _contexto.Database.CanConnectAsync(cancellationToken);
        return conectado
            ? HealthCheckResult.Healthy("Conexión MySQL operativa.")
            : HealthCheckResult.Unhealthy("No fue posible conectar con MySQL.");
    }
}
