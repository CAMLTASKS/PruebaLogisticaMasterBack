using Logistics.Application.DTOs;

namespace Logistics.Application.Ports.Inbound;

/// <summary>
/// Puerto de entrada (Lectura) para obtener el detalle completo de un envío y su factura por número de remesa.
/// </summary>
public interface ICasoUsoObtenerEnvioPorRemesa
{
    /// <summary>
    /// Consulta un envío y su factura asociada para visualización o reimpresión.
    /// </summary>
    Task<EnvioRegistradoDto> EjecutarAsync(long numeroRemesa, CancellationToken ct = default);
}
