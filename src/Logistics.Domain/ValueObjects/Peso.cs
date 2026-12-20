using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

/// <summary>
/// Objeto de valor que representa el peso del paquete en kilogramos (> 0).
/// Usa <see cref="decimal"/> para evitar imprecisiones de punto flotante en liquidación.
/// </summary>
public sealed class Peso : ObjetoValor
{
    /// <summary>Peso en kilogramos redondeado a 2 decimales.</summary>
    public decimal Kilogramos { get; }

    private Peso()
    {
    }

    private Peso(decimal kilogramos) => Kilogramos = kilogramos;

    /// <summary>
    /// Crea un objeto <see cref="Peso"/> validando que sea estrictamente positivo.
    /// </summary>
    public static Peso DesdeKilogramos(decimal kilogramos)
    {
        if (kilogramos <= 0m)
            throw new ReglaDominioException("El peso del paquete debe ser mayor a 0 kg.", "peso-invalido");

        return new Peso(decimal.Round(kilogramos, 2, MidpointRounding.AwayFromZero));
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> ObtenerComponentesIgualdad()
    {
        yield return Kilogramos;
    }

    /// <inheritdoc />
    public override string ToString() => $"{Kilogramos:0.##} kg";
}
