namespace Logistics.Application.DTOs;

/// <summary>
/// Configuración tarifaria vigente leída desde base de datos (sin valores quemados).
/// </summary>
public sealed record ConfiguracionTarifariaDto(
    decimal PesoBaseKg,
    decimal TarifaBaseCop,
    decimal TarifaKgAdicionalCop,
    decimal ValorDeclaradoMaximoCop,
    decimal VolumenMaximoM3,
    decimal TasaIva,
    IReadOnlyList<RangoValorDeclaradoDto> Rangos);
