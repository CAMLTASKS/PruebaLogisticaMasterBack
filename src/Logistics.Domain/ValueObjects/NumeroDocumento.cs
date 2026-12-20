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
    public string Valor { get; }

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
        if (string.IsNullOrWhiteSpace(valor))
            throw new ReglaDominioException("El número de documento es obligatorio.", "numero-documento-invalido");

        var normalizado = valor.Trim();

        // Se valida el patrón permitido según el tipo de documento seleccionado
        var esValido = tipo switch
        {
            TipoDocumento.CC => RegexCc().IsMatch(normalizado),
            TipoDocumento.NIT => RegexNit().IsMatch(normalizado),
            TipoDocumento.CE => RegexCe().IsMatch(normalizado),
            TipoDocumento.Pasaporte => RegexPasaporte().IsMatch(normalizado),
            _ => false
        };

        if (!esValido)
            throw new ReglaDominioException(
                $"El número de documento '{normalizado}' no cumple el formato válido para {tipo}.",
                "numero-documento-invalido");

        return new NumeroDocumento(tipo, normalizado.ToUpperInvariant());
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
