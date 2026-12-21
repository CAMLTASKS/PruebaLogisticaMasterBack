using Logistics.Domain.Exceptions;

namespace Logistics.Domain.Entities;

/// <summary>
/// Rango de valor declarado para determinar el porcentaje de recargo sobre el flete bruto.
/// Aplica la regla: MontoMinimoExclusivo &lt; ValorDeclarado &lt;= MontoMaximoInclusivo.
/// </summary>
public sealed class RangoValorDeclarado
{
    /// <summary>Identificador del rango en persistencia.</summary>
    public int Id { get; private set; }

    /// <summary>Límite inferior exclusivo del rango en COP.</summary>
    public decimal MontoMinimoExclusivo { get; private set; }

    /// <summary>Límite superior inclusivo del rango en COP.</summary>
    public decimal MontoMaximoInclusivo { get; private set; }

    /// <summary>Tasa de recargo aplicada sobre el valor bruto (ej. 0.015 = 1.5%).</summary>
    public decimal TasaRecargo { get; private set; }

    /// <summary>Indica si el rango está activo para liquidación.</summary>
    public bool Activo { get; private set; }

    private RangoValorDeclarado()
    {
    }

    /// <summary>
    /// Crea un rango de valor declarado validando consistencia de límites y tasa.
    /// </summary>
    public RangoValorDeclarado(
        decimal montoMinimoExclusivo,
        decimal montoMaximoInclusivo,
        decimal tasaRecargo,
        bool activo = true,
        int id = 0)
    {
        if (montoMinimoExclusivo < 0m)
            throw new ConfiguracionTarifariaException("El límite inferior del rango no puede ser negativo.");
        if (montoMaximoInclusivo <= montoMinimoExclusivo)
            throw new ConfiguracionTarifariaException("El límite superior del rango debe ser mayor que el inferior.");
        if (tasaRecargo < 0m)
            throw new ConfiguracionTarifariaException("La tasa de recargo no puede ser negativa.");

        Id = id;
        MontoMinimoExclusivo = montoMinimoExclusivo;
        MontoMaximoInclusivo = montoMaximoInclusivo;
        TasaRecargo = tasaRecargo;
        Activo = activo;
    }

    /// <summary>
    /// Indica si el valor declarado ingresado cae dentro de este rango activo.
    /// </summary>
    public bool AplicaPara(decimal montoDeclarado)
        => Activo && montoDeclarado > MontoMinimoExclusivo && montoDeclarado <= MontoMaximoInclusivo;

    /// <summary>
    /// Actualiza la tasa de recargo y el estado de activación del rango.
    /// </summary>
    public void Actualizar(decimal nuevaTasaRecargo, bool activo)
    {
        if (nuevaTasaRecargo < 0m || nuevaTasaRecargo > 1m)
            throw new ConfiguracionTarifariaException("La tasa de recargo debe estar entre 0 y 1 (ej. 0.015 para 1.5%).");

        TasaRecargo = nuevaTasaRecargo;
        Activo = activo;
    }
}
