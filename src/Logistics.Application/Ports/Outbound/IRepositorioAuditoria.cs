using Logistics.Domain.Entities;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para persistir y consultar registros inmutables en la bitácora <c>audit_logs</c>.
/// </summary>
public interface IRepositorioAuditoria
{
    /// <summary>Agrega un nuevo registro de auditoría al contexto transaccional actual.</summary>
    Task RegistrarAsync(RegistroAuditoria registro, CancellationToken ct = default);

    /// <summary>Consulta los registros de auditoría más recientes ordenados descendentemente por fecha UTC.</summary>
    Task<IReadOnlyList<RegistroAuditoria>> ListarRecientesAsync(int limite = 100, CancellationToken ct = default);
}
