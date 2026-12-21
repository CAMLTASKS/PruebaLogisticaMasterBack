namespace Logistics.Application.Exceptions;

/// <summary>
/// Excepción lanzada cuando los datos de entrada de una solicitud no superan la validación estructural o de formato en servidor.
/// Se traduce a HTTP 400 Bad Request (ValidationProblemDetails RFC 7807) en la capa API.
/// </summary>
public sealed class ValidacionEntradaException : Exception
{
    /// <summary>Diccionario de errores agrupados por nombre de campo.</summary>
    public IReadOnlyDictionary<string, string[]> Errores { get; }

    /// <summary>
    /// Inicializa la excepción de validación con el detalle por campo.
    /// </summary>
    public ValidacionEntradaException(IReadOnlyDictionary<string, string[]> errores)
        : base("Uno o más campos de la solicitud contienen errores de validación.")
    {
        Errores = errores;
    }
}
