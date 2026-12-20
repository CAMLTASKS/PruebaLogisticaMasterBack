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
    public string PrimerNombre { get; } = string.Empty;

    /// <summary>Casilla 2: Segundo nombre (opcional).</summary>
    public string? SegundoNombre { get; }

    /// <summary>Casilla 3: Primer apellido (obligatorio).</summary>
    public string PrimerApellido { get; } = string.Empty;

    /// <summary>Casilla 4: Segundo apellido (opcional).</summary>
    public string? SegundoApellido { get; }

    private NombrePersona()
    {
    }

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
        string primerNombreValido = ValidarParte(primerNombre, "Primer nombre", esObligatorio: true)!;
        string? segundoNombreValido = ValidarParte(segundoNombre, "Segundo nombre", esObligatorio: false);
        string primerApellidoValido = ValidarParte(primerApellido, "Primer apellido", esObligatorio: true)!;
        string? segundoApellidoValido = ValidarParte(segundoApellido, "Segundo apellido", esObligatorio: false);

        return new NombrePersona(
            primerNombreValido,
            segundoNombreValido,
            primerApellidoValido,
            segundoApellidoValido);
    }

    /// <summary>
    /// Valida una casilla individual de nombre o apellido sin lanzar excepción (reutilizable por validadores).
    /// </summary>
    public static bool TryValidarParte(
        string? valor,
        string nombreCampo,
        bool esObligatorio,
        out string? valorNormalizado,
        out string mensajeError)
    {
        valorNormalizado = null;

        if (string.IsNullOrWhiteSpace(valor))
        {
            if (esObligatorio)
            {
                mensajeError = $"{nombreCampo} es obligatorio.";
                return false;
            }

            mensajeError = string.Empty;
            return true;
        }

        string limpio = valor.Trim();
        if (limpio.Length > 50 || !RegexSoloLetras().IsMatch(limpio))
        {
            mensajeError = $"{nombreCampo} solo puede contener letras (incluidas tildes y ñ) y máximo 50 caracteres.";
            return false;
        }

        valorNormalizado = limpio;
        mensajeError = string.Empty;
        return true;
    }

    private static string? ValidarParte(string? valor, string nombreCampo, bool esObligatorio)
    {
        if (!TryValidarParte(valor, nombreCampo, esObligatorio, out string? valorNormalizado, out string mensajeError))
            throw new ReglaDominioException(mensajeError, "nombre-persona-invalido");

        return valorNormalizado;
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
