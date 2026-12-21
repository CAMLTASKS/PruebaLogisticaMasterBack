using Logistics.Application.Ports.Outbound;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore.Storage;

namespace Logistics.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementación de <see cref="IUnidadTrabajo"/> sobre <see cref="LogisticsDbContext"/>
/// para garantizar atomicidad entre consecutivo de remesa, envío y factura.
/// </summary>
public sealed class UnidadTrabajoEfCore : IUnidadTrabajo, IAsyncDisposable
{
    private readonly LogisticsDbContext _contexto;
    private IDbContextTransaction? _transaccionActual;

    /// <summary>
    /// Inicializa la unidad de trabajo con el contexto de base de datos.
    /// </summary>
    public UnidadTrabajoEfCore(LogisticsDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task IniciarTransaccionAsync(CancellationToken ct = default)
    {
        if (_transaccionActual is not null)
            return;

        _transaccionActual = await _contexto.Database.BeginTransactionAsync(ct);
    }

    /// <inheritdoc />
    public async Task ConfirmarTransaccionAsync(CancellationToken ct = default)
    {
        if (_transaccionActual is null)
            return;

        await _transaccionActual.CommitAsync(ct);
        await _transaccionActual.DisposeAsync();
        _transaccionActual = null;
    }

    /// <inheritdoc />
    public async Task RevertirTransaccionAsync(CancellationToken ct = default)
    {
        if (_transaccionActual is null)
            return;

        await _transaccionActual.RollbackAsync(ct);
        await _transaccionActual.DisposeAsync();
        _transaccionActual = null;
    }

    /// <inheritdoc />
    public Task<int> GuardarCambiosAsync(CancellationToken ct = default)
        => _contexto.SaveChangesAsync(ct);

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_transaccionActual is not null)
        {
            await _transaccionActual.DisposeAsync();
            _transaccionActual = null;
        }
    }
}
