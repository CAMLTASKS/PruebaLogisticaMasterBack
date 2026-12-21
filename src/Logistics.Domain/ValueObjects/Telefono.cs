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
    public string Valor { get; } = string.Empty;

    private Telefono()
    {
    }

    private Telefono(string valor) => Valor = valor;

    /// <summary>
    /// Crea y valida un teléfono obligatorio de 7 a 10 dígitos numéricos.
    /// </summary>
    public static Telefono Crear(string valor)
    {
        if (!TryCrear(valor, out Telefono? telefono, out string mensajeError))
            throw new ReglaDominioException(mensajeError, "telefono-invalido");

        return telefono!;
    }

    /// <summary>
    /// Intenta crear y validar un <see cref="Telefono"/> sin lanzar excepción (reutilizable por validadores).
    /// </summary>
    public static bool TryCrear(string? valor, out Telefono? telefono, out string mensajeError)
    {
        telefono = null;

        if (string.IsNullOrWhiteSpace(valor))
        {
            mensajeError = "El teléfono es obligatorio.";
            return false;
        }

        string limpio = valor.Trim();
        if (!RegexSoloDigitos().IsMatch(limpio))
        {
            mensajeError = "El teléfono debe contener únicamente dígitos numéricos (7 a 10 dígitos, sin espacios).";
            return false;
        }

        telefono = new Telefono(limpio);
        mensajeError = string.Empty;
        return true;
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
