using Logistics.Domain.Entities;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para persistencia de facturas de venta.
/// </summary>
public interface IRepositorioFacturas
{
    /// <summary>Registra una factura de venta asociada a un envío.</summary>
    Task AgregarAsync(FacturaVenta factura, CancellationToken ct = default);
}
