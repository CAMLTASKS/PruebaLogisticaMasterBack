using Logistics.Application.Ports.Outbound;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repositorio EF Core para persistir y consultar registros inmutables de auditoría.
/// </summary>
public sealed class RepositorioAuditoriaEfCore : IRepositorioAuditoria
{
    private readonly LogisticsDbContext _contexto;

    /// <summary>
    /// Inicializa el repositorio con el contexto de base de datos.
    /// </summary>
    public RepositorioAuditoriaEfCore(LogisticsDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task RegistrarAsync(RegistroAuditoria registro, CancellationToken ct = default)
        => await _contexto.RegistrosAuditoria.AddAsync(registro, ct);

    /// <inheritdoc />
    public async Task<IReadOnlyList<RegistroAuditoria>> ListarRecientesAsync(int limite = 100, CancellationToken ct = default)
    {
        int tope = Math.Clamp(limite, 1, 200);
        return await _contexto.RegistrosAuditoria
            .AsNoTracking()
            .OrderByDescending(a => a.FechaUtc)
            .Take(tope)
            .ToListAsync(ct);
    }
}
