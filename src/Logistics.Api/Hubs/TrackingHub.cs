using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Logistics.Api.Hubs;

/// <summary>
/// Hub de SignalR para transmitir en tiempo real nuevas remesas y cambios de estado logístico.
/// Requiere autenticación JWT Bearer.
/// </summary>
[Authorize]
public sealed class TrackingHub : Hub
{
}
