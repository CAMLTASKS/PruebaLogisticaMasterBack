using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Services;

/// <summary>
/// Servicio de dominio puro encargado de validar límites operativos y calcular la liquidación oficial del envío.
/// Toda aritmética monetaria utiliza <see cref="decimal"/> y redondeo comercial <see cref="MidpointRounding.AwayFromZero"/>.
/// </summary>
public static class CalculadoraTarifasEnvio
{
    /// <summary>
    /// Valida volumen y valor declarado contra las reglas vigentes y liquida flete bruto, recargo, subtotal, IVA y total.
    /// </summary>
    /// <param name="peso">Peso validado del paquete en kilogramos.</param>
    /// <param name="dimensiones">Dimensiones validadas (largo, ancho, alto) en metros.</param>
    /// <param name="valorDeclarado">Valor declarado del paquete en COP.</param>
    /// <param name="reglas">Reglas tarifarias vigentes leídas desde base de datos.</param>
    /// <returns>Desglose completo de la liquidación en <see cref="ResultadoLiquidacion"/>.</returns>
    /// <exception cref="LimiteVolumenExcedidoException">Si el volumen supera <see cref="ReglasTarifarias.VolumenMaximoM3"/>.</exception>
    /// <exception cref="LimiteValorDeclaradoExcedidoException">Si el valor declarado supera <see cref="ReglasTarifarias.ValorDeclaradoMaximoCop"/>.</exception>
    public static ResultadoLiquidacion Calcular(
        Peso peso,
        Dimensiones dimensiones,
        Dinero valorDeclarado,
        ReglasTarifarias reglas)
    {
        ArgumentNullException.ThrowIfNull(peso);
        ArgumentNullException.ThrowIfNull(dimensiones);
        ArgumentNullException.ThrowIfNull(valorDeclarado);
        ArgumentNullException.ThrowIfNull(reglas);

        // 1. Validación de límite volumétrico (ej. <= 1.2 m³)
        Volumen volumen = dimensiones.Volumen;
        if (volumen.MetrosCubicos > reglas.VolumenMaximoM3)
            throw new LimiteVolumenExcedidoException(volumen.MetrosCubicos, reglas.VolumenMaximoM3);

        // 2. Validación de tope máximo de valor declarado (ej. <= $1.500.000 COP)
        if (valorDeclarado.Monto > reglas.ValorDeclaradoMaximoCop)
            throw new LimiteValorDeclaradoExcedidoException(valorDeclarado.Monto, reglas.ValorDeclaradoMaximoCop);

        // 3. Flete bruto por peso: tarifa base hasta peso base; cada kilo adicional se cobra completo (Ceiling)
        decimal kilosExtra = peso.Kilogramos > reglas.PesoBaseKg
            ? Math.Ceiling(peso.Kilogramos - reglas.PesoBaseKg)
            : 0m;

        decimal valorBruto = Redondear2(reglas.TarifaBaseCop + (kilosExtra * reglas.TarifaKgAdicionalCop));

        // 4. Cargo por valor declarado según escala vigente
        RangoValorDeclarado rango = reglas.ObtenerRangoPara(valorDeclarado.Monto);
        decimal cargoValorDeclarado = Redondear2(valorBruto * rango.TasaRecargo);

        // 5. Consolidación financiera: subtotal + IVA discriminado = total
        decimal subtotal = Redondear2(valorBruto + cargoValorDeclarado);
        decimal valorIva = Redondear2(subtotal * reglas.TasaIva);
        decimal total = Redondear2(subtotal + valorIva);

        return new ResultadoLiquidacion(
            Volumen: volumen,
            TarifaBase: Redondear2(reglas.TarifaBaseCop),
            TarifaKgAdicional: Redondear2(reglas.TarifaKgAdicionalCop),
            ValorBruto: valorBruto,
            TasaRecargo: rango.TasaRecargo,
            CargoValorDeclarado: cargoValorDeclarado,
            Subtotal: subtotal,
            TasaIva: reglas.TasaIva,
            ValorIva: valorIva,
            Total: total);
    }

    private static decimal Redondear2(decimal valor)
        => decimal.Round(valor, 2, MidpointRounding.AwayFromZero);
}
