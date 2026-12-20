using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

/// <summary>
/// Objeto de valor que representa el volumen del paquete en metros cúbicos (m³) con precisión exacta de 6 decimales.
/// </summary>
public sealed class Volumen : ObjetoValor
{
    /// <summary>Volumen calculado en m³.</summary>
    public decimal MetrosCubicos { get; }

    private Volumen()
    {
    }

    private Volumen(decimal metrosCubicos) => MetrosCubicos = metrosCubicos;

    /// <summary>
    /// Crea un volumen validando que sea mayor a 0 m³.
    /// </summary>
    public static Volumen DesdeMetrosCubicos(decimal metrosCubicos)
    {
        if (metrosCubicos <= 0m)
            throw new ReglaDominioException("El volumen debe ser mayor a 0 m³.", "volumen-invalido");

        return new Volumen(decimal.Round(metrosCubicos, 6, MidpointRounding.AwayFromZero));
    }

    /// <summary>
    /// Calcula el volumen (L × A × H) usando aritmética decimal exacta.
    /// </summary>
    public static Volumen DesdeDimensiones(decimal largoM, decimal anchoM, decimal altoM)
        => DesdeMetrosCubicos(largoM * anchoM * altoM);

    /// <inheritdoc />
    protected override IEnumerable<object?> ObtenerComponentesIgualdad()
    {
        yield return MetrosCubicos;
    }

    /// <inheritdoc />
    public override string ToString() => $"{MetrosCubicos:0.######} m³";
}
