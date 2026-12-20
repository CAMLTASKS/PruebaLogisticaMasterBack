using System.Text.RegularExpressions;
using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

/// <summary>
/// Objeto de valor que representa un número telefónico compuesto únicamente por dígitos enteros.
/// </summary>
public sealed partial class Telefono : ObjetoValor
{
    /// <summary>Número telefónico sin espacios ni caracteres no numéricos.</summary>
    public string Valor { get; }

    private Telefono(string valor) => Valor = valor;

    /// <summary>
    /// Crea y valida un teléfono obligatorio de 7 a 10 dígitos numéricos.
    /// </summary>
    public static Telefono Crear(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ReglaDominioException("El teléfono es obligatorio.", "telefono-invalido");

        var limpio = valor.Trim();
        if (!RegexSoloDigitos().IsMatch(limpio))
            throw new ReglaDominioException(
                "El teléfono debe contener únicamente dígitos numéricos (7 a 10 dígitos, sin espacios).",
                "telefono-invalido");

        return new Telefono(limpio);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> ObtenerComponentesIgualdad()
    {
        yield return Valor;
    }

    /// <inheritdoc />
    public override string ToString() => Valor;

    [GeneratedRegex(@"^\d{7,10}$")]
    private static partial Regex RegexSoloDigitos();
}
