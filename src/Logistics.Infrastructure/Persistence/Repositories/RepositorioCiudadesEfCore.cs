using Logistics.Application.Ports.Outbound;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

/// <summary>
/// Adaptador de salida EF Core para el catálogo geográfico DANE (<c>cities</c>).
/// </summary>
public sealed class RepositorioCiudadesEfCore : IRepositorioCiudades
{
    private readonly LogisticsDbContext _contexto;

    /// <summary>
    /// Inicializa el repositorio con el contexto de base de datos.
    /// </summary>
    public RepositorioCiudadesEfCore(LogisticsDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Ciudad>> ListarTodasAsync(CancellationToken ct = default)
        => await _contexto.Ciudades
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .ToListAsync(ct);

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<string, Ciudad>> ObtenerPorCodigosAsync(
        IReadOnlyCollection<string> codigosDane,
        CancellationToken ct = default)
    {
        if (codigosDane.Count == 0)
            return new Dictionary<string, Ciudad>(StringComparer.OrdinalIgnoreCase);

        // Una sola consulta SQL IN (...) para evitar múltiples round-trips
        List<Ciudad> encontradas = await _contexto.Ciudades
            .AsNoTracking()
            .Where(c => codigosDane.Contains(c.Codigo))
            .ToListAsync(ct);

        return encontradas.ToDictionary(c => c.Codigo, StringComparer.OrdinalIgnoreCase);
    }
}
