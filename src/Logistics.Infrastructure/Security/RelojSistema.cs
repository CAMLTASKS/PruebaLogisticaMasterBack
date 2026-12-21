using Logistics.Application.Ports.Outbound;

namespace Logistics.Infrastructure.Security;

/// <summary>
/// Implementación del reloj del sistema en UTC.
/// </summary>
public sealed class RelojSistema : IRelojSistema
{
    /// <inheritdoc />
    public DateTime UtcAhora => DateTime.UtcNow;
}
