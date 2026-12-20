using Logistics.Domain.Entities;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para lectura viva de parámetros tarifarios y rangos de valor declarado.
/// </summary>
public interface IRepositorioConfiguracionTarifaria
{
    /// <summary>Construye el agregado <see cref="ReglasTarifarias"/> desde los registros vigentes en BD.</summary>
    Task<ReglasTarifarias> ObtenerReglasVigentesAsync(CancellationToken ct = default);
}
