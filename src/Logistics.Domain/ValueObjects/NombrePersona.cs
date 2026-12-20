using System.Text.RegularExpressions;
using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

/// <summary>
/// Objeto de valor para nombres y apellidos estructurados en 4 casillas independientes.
/// Permite únicamente letras Unicode (incluidas tildes y ñ) y espacios internos simples.
/// </summary>
public sealed partial class NombrePersona : ObjetoValor
{
    /// <summary>Casilla 1: Primer nombre (obligatorio).</summary>
    public string PrimerNombre { get; }

    /// <summary>Casilla 2: Segundo nombre (opcional).</summary>
    public string? SegundoNombre { get; }

    /// <summary>Casilla 3: Primer apellido (obligatorio).</summary>
    public string PrimerApellido { get; }

    /// <summary>Casilla 4: Segundo apellido (opcional).</summary>
    public string? SegundoApellido { get; }

    /// <summary>Nombre completo concatenando las casillas diligenciadas.</summary>
    public string NombreCompleto => string.Join(
        ' ',
        new[] { PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido }
            .Where(parte => !string.IsNullOrWhiteSpace(parte)));

    private NombrePersona(string primerNombre, string? segundoNombre, string primerApellido, string? segundoApellido)
    {
        PrimerNombre = primerNombre;
        SegundoNombre = segundoNombre;
        PrimerApellido = primerApellido;
        SegundoApellido = segundoApellido;
    }

    /// <summary>
    /// Crea y valida las 4 casillas de nombres y apellidos de remitente o destinatario.
    /// </summary>
    public static NombrePersona Crear(
        string primerNombre,
        string? segundoNombre,
        string primerApellido,
        string? segundoApellido)
    {
        var primerNombreValido = ValidarParteObligatoria(primerNombre, "Primer nombre");
        var segundoNombreValido = ValidarParteOpcional(segundoNombre, "Segundo nombre");
        var primerApellidoValido = ValidarParteObligatoria(primerApellido, "Primer apellido");
        var segundoApellidoValido = ValidarParteOpcional(segundoApellido, "Segundo apellido");

        return new NombrePersona(
            primerNombreValido,
            segundoNombreValido,
            primerApellidoValido,
            segundoApellidoValido);
    }

    private static string ValidarParteObligatoria(string valor, string nombreCampo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ReglaDominioException($"{nombreCampo} es obligatorio.", "nombre-persona-invalido");

        var limpio = valor.Trim();
        if (limpio.Length > 50 || !RegexSoloLetras().IsMatch(limpio))
            throw new ReglaDominioException(
                $"{nombreCampo} solo puede contener letras (incluidas tildes y ñ) y máximo 50 caracteres.",
                "nombre-persona-invalido");

        return limpio;
    }

    private static string? ValidarParteOpcional(string? valor, string nombreCampo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        var limpio = valor.Trim();
        if (limpio.Length > 50 || !RegexSoloLetras().IsMatch(limpio))
            throw new ReglaDominioException(
                $"{nombreCampo} solo puede contener letras (incluidas tildes y ñ) y máximo 50 caracteres.",
                "nombre-persona-invalido");

        return limpio;
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> ObtenerComponentesIgualdad()
    {
        yield return PrimerNombre;
        yield return SegundoNombre;
        yield return PrimerApellido;
        yield return SegundoApellido;
    }

    /// <inheritdoc />
    public override string ToString() => NombreCompleto;

    // Acepta letras Unicode (\p{L}) con espacios simples internos (ej. "De la Rosa")
    [GeneratedRegex(@"^\p{L}+(?: \p{L}+)*$")]
    private static partial Regex RegexSoloLetras();
}
