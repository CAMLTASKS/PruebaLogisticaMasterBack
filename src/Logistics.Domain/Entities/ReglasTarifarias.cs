using Logistics.Domain.Exceptions;

namespace Logistics.Domain.Entities;

/// <summary>
/// Agregado inmutable con las reglas tarifarias vigentes leídas desde base de datos.
/// Valida en construcción que no existan huecos ni solapes entre los rangos de valor declarado.
/// </summary>
public sealed class ReglasTarifarias
{
    /// <summary>Peso base incluido en la tarifa plana (kg).</summary>
    public decimal PesoBaseKg { get; }

    /// <summary>Tarifa base fija en COP para pesos hasta <see cref="PesoBaseKg"/>.</summary>
    public decimal TarifaBaseCop { get; }

    /// <summary>Tarifa adicional en COP por cada kg que exceda el peso base.</summary>
    public decimal TarifaKgAdicionalCop { get; }

    /// <summary>Tope máximo legal de valor declarado permitido en COP.</summary>
    public decimal ValorDeclaradoMaximoCop { get; }

    /// <summary>Capacidad volumétrica máxima de admisión en m³.</summary>
    public decimal VolumenMaximoM3 { get; }

    /// <summary>Tasa de impuesto IVA (ej. 0.19 = 19%).</summary>
    public decimal TasaIva { get; }

    /// <summary>Lista ordenada y continua de rangos activos de valor declarado.</summary>
    public IReadOnlyList<RangoValorDeclarado> Rangos { get; }

    /// <summary>
    /// Construye y valida la integridad completa de la configuración tarifaria vigente.
    /// </summary>
    public ReglasTarifarias(
        decimal pesoBaseKg,
        decimal tarifaBaseCop,
        decimal tarifaKgAdicionalCop,
        decimal valorDeclaradoMaximoCop,
        decimal volumenMaximoM3,
        decimal tasaIva,
        IEnumerable<RangoValorDeclarado> rangos)
    {
        if (pesoBaseKg <= 0m)
            throw new ConfiguracionTarifariaException("BASE_WEIGHT_KG debe ser mayor a 0.");
        if (tarifaBaseCop <= 0m)
            throw new ConfiguracionTarifariaException("BASE_FARE_COP debe ser mayor a 0.");
        if (tarifaKgAdicionalCop < 0m)
            throw new ConfiguracionTarifariaException("EXTRA_KG_FARE_COP no puede ser negativo.");
        if (valorDeclaradoMaximoCop <= 0m)
            throw new ConfiguracionTarifariaException("MAX_DECLARED_VALUE_COP debe ser mayor a 0.");
        if (volumenMaximoM3 <= 0m)
            throw new ConfiguracionTarifariaException("MAX_VOLUME_M3 debe ser mayor a 0.");
        if (tasaIva < 0m)
            throw new ConfiguracionTarifariaException("IVA_RATE no puede ser negativo.");

        List<RangoValorDeclarado> rangosActivos = (rangos ?? throw new ConfiguracionTarifariaException("La lista de rangos de valor declarado es obligatoria."))
            .Where(r => r.Activo)
            .OrderBy(r => r.MontoMinimoExclusivo)
            .ToList();

        // Se verifica que los rangos cubran desde 0 hasta MAX_DECLARED_VALUE_COP sin huecos ni solapes
        ValidarContinuidadRangos(rangosActivos, valorDeclaradoMaximoCop);

        PesoBaseKg = pesoBaseKg;
        TarifaBaseCop = tarifaBaseCop;
        TarifaKgAdicionalCop = tarifaKgAdicionalCop;
        ValorDeclaradoMaximoCop = valorDeclaradoMaximoCop;
        VolumenMaximoM3 = volumenMaximoM3;
        TasaIva = tasaIva;
        Rangos = rangosActivos;
    }

    /// <summary>
    /// Obtiene el rango tarifario correspondiente al valor declarado.
    /// </summary>
    public RangoValorDeclarado ObtenerRangoPara(decimal montoDeclarado)
    {
        RangoValorDeclarado? rango = Rangos.FirstOrDefault(r => r.AplicaPara(montoDeclarado));
        if (rango is null)
            throw new ConfiguracionTarifariaException(
                $"No existe un rango tarifario activo para el valor declarado {montoDeclarado:N2} COP.");

        return rango;
    }

    private static void ValidarContinuidadRangos(
        IReadOnlyList<RangoValorDeclarado> rangosActivos,
        decimal valorDeclaradoMaximoCop)
    {
        if (rangosActivos.Count == 0)
            throw new ConfiguracionTarifariaException("Debe existir al menos un rango activo de valor declarado.");

        if (rangosActivos[0].MontoMinimoExclusivo != 0m)
            throw new ConfiguracionTarifariaException("El primer rango activo debe iniciar en 0.");

        for (int i = 1; i < rangosActivos.Count; i++)
        {
            RangoValorDeclarado anterior = rangosActivos[i - 1];
            RangoValorDeclarado actual = rangosActivos[i];

            if (actual.MontoMinimoExclusivo != anterior.MontoMaximoInclusivo)
                throw new ConfiguracionTarifariaException(
                    $"Los rangos de valor declarado tienen un hueco o solape entre {anterior.MontoMaximoInclusivo:N2} y {actual.MontoMinimoExclusivo:N2}.");
        }

        decimal maximoFinal = rangosActivos[^1].MontoMaximoInclusivo;
        if (maximoFinal != valorDeclaradoMaximoCop)
            throw new ConfiguracionTarifariaException(
                $"El tope del último rango ({maximoFinal:N2}) debe coincidir con MAX_DECLARED_VALUE_COP ({valorDeclaradoMaximoCop:N2}).");
    }
}
