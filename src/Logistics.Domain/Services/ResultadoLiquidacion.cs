using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Services;

/// <summary>
/// Resultado inmutable de la liquidación matemática oficial de un envío.
/// </summary>
/// <param name="Volumen">Volumen calculado del paquete (m³).</param>
/// <param name="TarifaBase">Tarifa base aplicada (COP).</param>
/// <param name="TarifaKgAdicional">Valor por kilogramo adicional aplicado (COP).</param>
/// <param name="ValorBruto">Valor bruto del flete por peso (COP).</param>
/// <param name="TasaRecargo">Porcentaje de recargo según rango de valor declarado.</param>
/// <param name="CargoValorDeclarado">Cargo monetario por valor declarado (COP).</param>
/// <param name="Subtotal">Subtotal liquidado (Valor Bruto + Cargo por Valor Declarado).</param>
/// <param name="TasaIva">Tasa de IVA aplicada.</param>
/// <param name="ValorIva">Valor del impuesto IVA discriminado (COP).</param>
/// <param name="Total">Total a pagar por el envío (Subtotal + IVA).</param>
public sealed record ResultadoLiquidacion(
    Volumen Volumen,
    decimal TarifaBase,
    decimal TarifaKgAdicional,
    decimal ValorBruto,
    decimal TasaRecargo,
    decimal CargoValorDeclarado,
    decimal Subtotal,
    decimal TasaIva,
    decimal ValorIva,
    decimal Total);
