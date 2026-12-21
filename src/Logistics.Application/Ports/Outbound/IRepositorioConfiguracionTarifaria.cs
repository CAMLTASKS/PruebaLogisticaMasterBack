using Logistics.Domain.Entities;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para lectura viva de parámetros tarifarios y rangos de valor declarado.
/// </summary>
public interface IRepositorioConfiguracionTarifaria
{
    /// <summary>Construye el agregado <see cref="ReglasTarifarias"/> desde los registros vigentes en BD.</summary>
    Task<ReglasTarifarias> ObtenerReglasVigentesAsync(CancellationToken ct = default);

    /// <summary>Lista todos los parámetros tarifarios registrados.</summary>
    Task<IReadOnlyList<ParametroTarifario>> ListarParametrosAsync(CancellationToken ct = default);

    /// <summary>Obtiene un parámetro tarifario con seguimiento para actualización.</summary>
    Task<ParametroTarifario?> ObtenerParametroPorClaveAsync(string clave, CancellationToken ct = default);

    /// <summary>Lista todos los rangos de valor declarado registrados.</summary>
    Task<IReadOnlyList<RangoValorDeclarado>> ListarRangosAsync(CancellationToken ct = default);

    /// <summary>Obtiene un rango de valor declarado con seguimiento para actualización.</summary>
    Task<RangoValorDeclarado?> ObtenerRangoPorIdAsync(int id, CancellationToken ct = default);
}
