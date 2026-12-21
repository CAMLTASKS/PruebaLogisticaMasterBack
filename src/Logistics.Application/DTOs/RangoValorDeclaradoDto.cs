namespace Logistics.Application.DTOs;

/// <summary>
/// Rango vigente de valor declarado expuesto al frontend para pre-cálculo reactivo.
/// </summary>
public sealed record RangoValorDeclaradoDto(
    decimal MontoMinimoExclusivo,
    decimal MontoMaximoInclusivo,
    decimal TasaRecargo);
