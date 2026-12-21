using Logistics.Application.DTOs;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.Ports.Outbound;

namespace Logistics.Application.UseCases.Consultas.ObtenerConfiguracionTarifaria;

/// <summary>
/// Caso de uso de lectura (Consulta) para exponer los parámetros y rangos tarifarios vigentes desde BD.
/// </summary>
public sealed class CasoUsoObtenerConfiguracionTarifaria : ICasoUsoObtenerConfiguracionTarifaria
{
    private readonly IRepositorioConfiguracionTarifaria _repositorioTarifas;

    /// <summary>
    /// Inicializa la consulta tarifaria.
    /// </summary>
    public CasoUsoObtenerConfiguracionTarifaria(IRepositorioConfiguracionTarifaria repositorioTarifas)
    {
        _repositorioTarifas = repositorioTarifas;
    }

    /// <inheritdoc />
    public async Task<ConfiguracionTarifariaDto> EjecutarAsync(CancellationToken ct = default)
    {
        Domain.Entities.ReglasTarifarias reglas = await _repositorioTarifas.ObtenerReglasVigentesAsync(ct);

        List<RangoValorDeclaradoDto> rangosDto = reglas.Rangos
            .Select(r => new RangoValorDeclaradoDto(
                r.MontoMinimoExclusivo,
                r.MontoMaximoInclusivo,
                r.TasaRecargo))
            .ToList();

        return new ConfiguracionTarifariaDto(
            reglas.PesoBaseKg,
            reglas.TarifaBaseCop,
            reglas.TarifaKgAdicionalCop,
            reglas.ValorDeclaradoMaximoCop,
            reglas.VolumenMaximoM3,
            reglas.TasaIva,
            rangosDto);
    }
}
