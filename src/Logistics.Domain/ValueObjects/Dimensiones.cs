using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

/// <summary>
/// Objeto de valor que agrupa largo, ancho y alto en metros y calcula su <see cref="Volumen"/> derivado.
/// </summary>
public sealed class Dimensiones : ObjetoValor
{
    /// <summary>Largo del paquete en metros.</summary>
    public decimal LargoM { get; }

    /// <summary>Ancho del paquete en metros.</summary>
    public decimal AnchoM { get; }

    /// <summary>Alto del paquete en metros.</summary>
    public decimal AltoM { get; }

    /// <summary>Volumen resultante en m³.</summary>
    public Volumen Volumen { get; } = null!;

    private Dimensiones()
    {
    }

    private Dimensiones(decimal largoM, decimal anchoM, decimal altoM)
    {
        LargoM = largoM;
        AnchoM = anchoM;
        AltoM = altoM;
        Volumen = Volumen.DesdeDimensiones(largoM, anchoM, altoM);
    }

    /// <summary>
    /// Crea las dimensiones del paquete validando que todas sean mayores a 0 metros.
    /// </summary>
    public static Dimensiones Crear(decimal largoM, decimal anchoM, decimal altoM)
    {
        if (largoM <= 0m || anchoM <= 0m || altoM <= 0m)
            throw new ReglaDominioException(
                "Las dimensiones (largo, ancho y alto) deben ser mayores a 0 metros.",
                "dimensiones-invalidas");

        return new Dimensiones(
            decimal.Round(largoM, 4, MidpointRounding.AwayFromZero),
            decimal.Round(anchoM, 4, MidpointRounding.AwayFromZero),
            decimal.Round(altoM, 4, MidpointRounding.AwayFromZero));
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> ObtenerComponentesIgualdad()
    {
        yield return LargoM;
        yield return AnchoM;
        yield return AltoM;
    }

    /// <inheritdoc />
    public override string ToString() => $"{LargoM:0.###} x {AnchoM:0.###} x {AltoM:0.###} m";
}
