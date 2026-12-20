using System.Text.RegularExpressions;
using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

/// <summary>
/// Objeto de valor para direcciones postales. Permite caracteres alfanuméricos, espacios y símbolos viales (# y -).
/// </summary>
public sealed partial class Direccion : ObjetoValor
{
    /// <summary>Dirección física normalizada.</summary>
    public string Valor { get; }

    private Direccion(string valor) => Valor = valor;

    /// <summary>
    /// Crea y valida una dirección de origen o destino.
    /// </summary>
    public static Direccion Crear(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ReglaDominioException("La dirección es obligatoria.", "direccion-invalida");

        var limpio = valor.Trim();
        if (limpio.Length > 150 || !RegexDireccion().IsMatch(limpio))
            throw new ReglaDominioException(
                "La dirección solo permite caracteres alfanuméricos, espacios, '#' y '-'.",
                "direccion-invalida");

        return new Direccion(limpio);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> ObtenerComponentesIgualdad()
    {
        yield return Valor;
    }

    /// <inheritdoc />
    public override string ToString() => Valor;

    [GeneratedRegex(@"^[\p{L}\p{N} #\-]+$")]
    private static partial Regex RegexDireccion();
}
