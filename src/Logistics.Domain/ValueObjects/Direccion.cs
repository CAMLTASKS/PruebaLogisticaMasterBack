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
    public string Valor { get; } = string.Empty;

    private Direccion()
    {
    }

    private Direccion(string valor) => Valor = valor;

    /// <summary>
    /// Crea y valida una dirección de origen o destino.
    /// </summary>
    public static Direccion Crear(string valor)
    {
        if (!TryCrear(valor, out Direccion? direccion, out string mensajeError))
            throw new ReglaDominioException(mensajeError, "direccion-invalida");

        return direccion!;
    }

    /// <summary>
    /// Intenta crear y validar una <see cref="Direccion"/> sin lanzar excepción (reutilizable por validadores).
    /// </summary>
    public static bool TryCrear(string? valor, out Direccion? direccion, out string mensajeError)
    {
        direccion = null;

        if (string.IsNullOrWhiteSpace(valor))
        {
            mensajeError = "La dirección es obligatoria.";
            return false;
        }

        string limpio = valor.Trim();
        if (limpio.Length > 150 || !RegexDireccion().IsMatch(limpio))
        {
            mensajeError = "La dirección solo permite caracteres alfanuméricos, espacios, '#' y '-'.";
            return false;
        }

        direccion = new Direccion(limpio);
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

    [GeneratedRegex(@"^[\p{L}\p{N} #\-]+$")]
    private static partial Regex RegexDireccion();
}
