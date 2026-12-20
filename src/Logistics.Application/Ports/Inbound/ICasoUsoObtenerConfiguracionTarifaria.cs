using Logistics.Application.DTOs;

namespace Logistics.Application.Ports.Inbound;

/// <summary>
/// Puerto de entrada (Lectura) para consultar las tarifas, límites y rangos vigentes desde base de datos.
/// </summary>
public interface ICasoUsoObtenerConfiguracionTarifaria
{
    /// <summary>
    /// Obtiene en vivo la configuración tarifaria vigente sin valores quemados.
    /// </summary>
    Task<ConfiguracionTarifariaDto> EjecutarAsync(CancellationToken ct = default);
}
