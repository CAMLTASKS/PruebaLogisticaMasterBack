using Logistics.Application.Ports.Outbound;
using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

/// <summary>
/// Adaptador de salida EF Core para lectura viva de parámetros tarifarios y rangos desde MySQL.
/// </summary>
public sealed class RepositorioConfiguracionTarifariaEfCore : IRepositorioConfiguracionTarifaria
{
    private readonly LogisticsDbContext _contexto;

    /// <summary>
    /// Inicializa el repositorio con el contexto de base de datos.
    /// </summary>
    public RepositorioConfiguracionTarifariaEfCore(LogisticsDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task<ReglasTarifarias> ObtenerReglasVigentesAsync(CancellationToken ct = default)
    {
        Dictionary<string, decimal> parametros = await _contexto.ParametrosTarifarios
            .AsNoTracking()
            .ToDictionaryAsync(p => p.Clave, p => p.ValorDecimal, StringComparer.OrdinalIgnoreCase, ct);

        List<RangoValorDeclarado> rangos = await _contexto.RangosValorDeclarado
            .AsNoTracking()
            .Where(r => r.Activo)
            .OrderBy(r => r.MontoMinimoExclusivo)
            .ToListAsync(ct);

        return new ReglasTarifarias(
            ObtenerParametro(parametros, "BASE_WEIGHT_KG"),
            ObtenerParametro(parametros, "BASE_FARE_COP"),
            ObtenerParametro(parametros, "EXTRA_KG_FARE_COP"),
            ObtenerParametro(parametros, "MAX_DECLARED_VALUE_COP"),
            ObtenerParametro(parametros, "MAX_VOLUME_M3"),
            ObtenerParametro(parametros, "IVA_RATE"),
            rangos);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ParametroTarifario>> ListarParametrosAsync(CancellationToken ct = default)
        => await _contexto.ParametrosTarifarios
            .AsNoTracking()
            .OrderBy(p => p.Clave)
            .ToListAsync(ct);

    /// <inheritdoc />
    public Task<ParametroTarifario?> ObtenerParametroPorClaveAsync(string clave, CancellationToken ct = default)
        => _contexto.ParametrosTarifarios.FirstOrDefaultAsync(p => p.Clave == clave, ct);

    /// <inheritdoc />
    public async Task<IReadOnlyList<RangoValorDeclarado>> ListarRangosAsync(CancellationToken ct = default)
        => await _contexto.RangosValorDeclarado
            .AsNoTracking()
            .OrderBy(r => r.MontoMinimoExclusivo)
            .ToListAsync(ct);

    /// <inheritdoc />
    public Task<RangoValorDeclarado?> ObtenerRangoPorIdAsync(int id, CancellationToken ct = default)
        => _contexto.RangosValorDeclarado.FirstOrDefaultAsync(r => r.Id == id, ct);

    private static decimal ObtenerParametro(IReadOnlyDictionary<string, decimal> parametros, string clave)
    {
        if (!parametros.TryGetValue(clave, out decimal valor))
            throw new ConfiguracionTarifariaException($"Falta el parámetro tarifario obligatorio '{clave}' en la base de datos.");

        return valor;
    }
}
