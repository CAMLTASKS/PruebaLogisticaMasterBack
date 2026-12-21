using Logistics.Application.DTOs;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para emitir notificaciones en tiempo real (SignalR) sobre eventos logísticos.
/// </summary>
public interface INotificadorTracking
{
    /// <summary>Notifica a los clientes conectados que se emitió una nueva remesa.</summary>
    Task NotificarEnvioCreadoAsync(EnvioRegistradoDto envio, CancellationToken ct = default);

    /// <summary>Notifica a los clientes conectados que cambió el estado o dirección de una remesa.</summary>
    Task NotificarSeguimientoActualizadoAsync(EnvioRegistradoDto envio, CancellationToken ct = default);
}
