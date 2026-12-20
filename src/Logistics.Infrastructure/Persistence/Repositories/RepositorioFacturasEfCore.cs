using Logistics.Application.Ports.Outbound;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;

namespace Logistics.Infrastructure.Persistence.Repositories;

/// <summary>
/// Adaptador de salida EF Core para persistencia de facturas de venta.
/// </summary>
public sealed class RepositorioFacturasEfCore : IRepositorioFacturas
{
    private readonly LogisticsDbContext _contexto;

    /// <summary>
    /// Inicializa el repositorio con el contexto de base de datos.
    /// </summary>
    public RepositorioFacturasEfCore(LogisticsDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task AgregarAsync(FacturaVenta factura, CancellationToken ct = default)
        => await _contexto.Facturas.AddAsync(factura, ct);
}
