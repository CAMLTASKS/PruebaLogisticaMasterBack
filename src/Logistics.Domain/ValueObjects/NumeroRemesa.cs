using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

/// <summary>
/// Objeto de valor para el consecutivo único de remesa (guía), cuyo inicio obligatorio es 1000001.
/// </summary>
public sealed class NumeroRemesa : ObjetoValor
{
    /// <summary>Consecutivo inicial exigido para la primera venta registrada.</summary>
    public const long ValorInicial = 1_000_001;

    /// <summary>Número consecutivo de la remesa.</summary>
    public long Valor { get; }

    private NumeroRemesa(long valor) => Valor = valor;

    /// <summary>
    /// Crea un número de remesa validando que sea mayor o igual a <see cref="ValorInicial"/>.
    /// </summary>
    public static NumeroRemesa Crear(long valor)
    {
        if (valor < ValorInicial)
            throw new ReglaDominioException(
                $"El número de remesa debe ser mayor o igual a {ValorInicial}.",
                "numero-remesa-invalido");

        return new NumeroRemesa(valor);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> ObtenerComponentesIgualdad()
    {
        yield return Valor;
    }

    /// <inheritdoc />
    public override string ToString() => Valor.ToString();
}
