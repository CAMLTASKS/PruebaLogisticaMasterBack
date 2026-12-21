using System.Text.RegularExpressions;
using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

/// <summary>
/// Objeto de valor que encapsula el tipo y número de documento validado según reglas de formato por tipo.
/// </summary>
public sealed partial class NumeroDocumento : ObjetoValor
{
    /// <summary>Tipo de documento de identificación.</summary>
    public TipoDocumento Tipo { get; }

    /// <summary>Número de documento normalizado en mayúsculas.</summary>
    public string Valor { get; } = string.Empty;

    private NumeroDocumento()
    {
    }

    private NumeroDocumento(TipoDocumento tipo, string valor)
    {
        Tipo = tipo;
        Valor = valor;
    }

    /// <summary>
    /// Crea y valida un número de documento acorde al <see cref="TipoDocumento"/> especificado.
    /// </summary>
    /// <param name="tipo">Tipo de documento (CC, CE, NIT, Pasaporte).</param>
    /// <param name="valor">Cadena con el número de documento.</param>
    /// <returns>Instancia válida de <see cref="NumeroDocumento"/>.</returns>
    public static NumeroDocumento Crear(TipoDocumento tipo, string valor)
    {
        if (!TryCrear(tipo, valor, out NumeroDocumento? documento, out string mensajeError))
            throw new ReglaDominioException(mensajeError, "numero-documento-invalido");

        return documento!;
    }

    /// <summary>
    /// Intenta crear y validar un <see cref="NumeroDocumento"/> sin lanzar excepción (reutilizable por validadores).
    /// </summary>
    public static bool TryCrear(
        TipoDocumento tipo,
        string? valor,
        out NumeroDocumento? documento,
        out string mensajeError)
    {
        documento = null;

        if (string.IsNullOrWhiteSpace(valor))
        {
            mensajeError = "El número de documento es obligatorio.";
            return false;
        }

        string normalizado = valor.Trim();

        // Se valida el patrón permitido según el tipo de documento seleccionado
        bool esValido = tipo switch
        {
            TipoDocumento.CC => RegexCc().IsMatch(normalizado),
            TipoDocumento.NIT => RegexNit().IsMatch(normalizado),
            TipoDocumento.CE => RegexCe().IsMatch(normalizado),
            TipoDocumento.Pasaporte => RegexPasaporte().IsMatch(normalizado),
            _ => false
        };

        if (!esValido)
        {
            mensajeError = $"El número de documento '{normalizado}' no cumple el formato válido para {tipo}.";
            return false;
        }

        documento = new NumeroDocumento(tipo, normalizado.ToUpperInvariant());
        mensajeError = string.Empty;
        return true;
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> ObtenerComponentesIgualdad()
    {
        yield return Tipo;
        yield return Valor;
    }

    /// <inheritdoc />
    public override string ToString() => $"{Tipo} {Valor}";

    [GeneratedRegex(@"^\d{6,10}$")]
    private static partial Regex RegexCc();

    [GeneratedRegex(@"^\d{9,10}$")]
    private static partial Regex RegexNit();

    [GeneratedRegex(@"^[A-Za-z0-9]{6,12}$")]
    private static partial Regex RegexCe();

    [GeneratedRegex(@"^[A-Za-z0-9]{5,16}$")]
    private static partial Regex RegexPasaporte();
}
