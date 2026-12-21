using Logistics.Application.Ports.Outbound;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repositorio EF Core para almacenamiento y consulta de claves de idempotencia.
/// </summary>
public sealed class RepositorioIdempotenciaEfCore : IRepositorioIdempotencia
{
    private readonly LogisticsDbContext _contexto;

    /// <summary>
    /// Inicializa el repositorio con el contexto de base de datos.
    /// </summary>
    public RepositorioIdempotenciaEfCore(LogisticsDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task<RegistroIdempotencia?> ObtenerPorClaveAsync(string clave, CancellationToken ct = default)
        => await _contexto.RegistrosIdempotencia
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Clave == clave, ct);

    /// <inheritdoc />
    public async Task AgregarAsync(RegistroIdempotencia registro, CancellationToken ct = default)
        => await _contexto.RegistrosIdempotencia.AddAsync(registro, ct);
}
