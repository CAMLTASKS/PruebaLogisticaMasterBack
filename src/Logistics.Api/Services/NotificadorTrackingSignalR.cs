using Logistics.Api.Hubs;
using Logistics.Application.DTOs;
using Logistics.Application.Ports.Outbound;
using Microsoft.AspNetCore.SignalR;

namespace Logistics.Api.Services;

/// <summary>
/// Adaptador SignalR para emitir eventos en tiempo real hacia los tableros de seguimiento conectados.
/// </summary>
public sealed class NotificadorTrackingSignalR : INotificadorTracking
{
    private readonly IHubContext<TrackingHub> _hubContext;
    private readonly ILogger<NotificadorTrackingSignalR> _logger;

    /// <summary>
    /// Inicializa el notificador con el contexto del hub de seguimiento.
    /// </summary>
    public NotificadorTrackingSignalR(
        IHubContext<TrackingHub> hubContext,
        ILogger<NotificadorTrackingSignalR> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task NotificarEnvioCreadoAsync(EnvioRegistradoDto envio, CancellationToken ct = default)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("EnvioCreado", envio, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No fue posible emitir la notificación SignalR EnvioCreado para remesa {Remesa}.", envio.NumeroRemesa);
        }
    }

    /// <inheritdoc />
    public async Task NotificarSeguimientoActualizadoAsync(EnvioRegistradoDto envio, CancellationToken ct = default)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("SeguimientoActualizado", envio, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No fue posible emitir la notificación SignalR SeguimientoActualizado para remesa {Remesa}.", envio.NumeroRemesa);
        }
    }
}
