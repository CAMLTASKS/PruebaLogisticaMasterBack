using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

/// <summary>
/// Objeto de valor monetario en pesos colombianos (COP) redondeado a 2 decimales con <see cref="MidpointRounding.AwayFromZero"/>.
/// </summary>
public sealed class Dinero : ObjetoValor
{
    /// <summary>Valor monetario en COP.</summary>
    public decimal Monto { get; }

    private Dinero()
    {
    }

    /// <summary>Instancia que representa cero pesos ($0.00).</summary>
    public static Dinero Cero => new(0m);

    private Dinero(decimal monto) => Monto = decimal.Round(monto, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Crea un monto monetario mayor o igual a cero.
    /// </summary>
    public static Dinero De(decimal monto)
    {
        if (monto < 0m)
            throw new ReglaDominioException("El monto monetario no puede ser negativo.", "dinero-invalido");

        return new Dinero(monto);
    }

    /// <summary>
    /// Crea un monto monetario estrictamente mayor a cero (ej. valor declarado).
    /// </summary>
    public static Dinero Positivo(decimal monto)
    {
        if (monto <= 0m)
            throw new ReglaDominioException("El monto debe ser mayor a cero.", "dinero-invalido");

        return new Dinero(monto);
    }

    /// <summary>
    /// Suma otro monto monetario devolviendo una nueva instancia inmutable.
    /// </summary>
    public Dinero Sumar(Dinero otro) => new(Monto + otro.Monto);

    /// <inheritdoc />
    protected override IEnumerable<object?> ObtenerComponentesIgualdad()
    {
        yield return Monto;
    }

    /// <inheritdoc />
    public override string ToString() => $"{Monto:N2} COP";
}
