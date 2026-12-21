using Logistics.Application.DTOs;

namespace Logistics.Application.Ports.Inbound;

/// <summary>
/// Puerto de entrada (Comando) para actualizar el estado logístico y la dirección de entrega de una remesa.
/// </summary>
public interface ICasoUsoActualizarSeguimientoEnvio
{
    /// <summary>
    /// Actualiza el estado operativo y opcionalmente la dirección de destino de un envío.
    /// </summary>
    Task<EnvioRegistradoDto> EjecutarAsync(
        long numeroRemesa,
        ActualizarSeguimientoSolicitudDto solicitud,
        CancellationToken ct = default);
}
