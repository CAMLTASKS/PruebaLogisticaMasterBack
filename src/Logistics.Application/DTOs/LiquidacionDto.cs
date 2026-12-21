namespace Logistics.Application.DTOs;

/// <summary>
/// Desglose financiero calculado en el dominio y persistido como snapshot inmutable.
/// </summary>
public sealed record LiquidacionDto(
    decimal TarifaBaseCop,
    decimal TarifaKgAdicionalCop,
    decimal ValorBrutoCop,
    decimal TasaRecargo,
    decimal CargoValorDeclaradoCop,
    decimal SubtotalCop,
    decimal TasaIva,
    decimal ValorIvaCop,
    decimal TotalCop);
