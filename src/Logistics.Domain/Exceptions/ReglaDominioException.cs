namespace Logistics.Domain.Exceptions;

/// <summary>
/// Excepción base del dominio para señalar violaciones a reglas e invariantes de negocio.
/// Será traducida a respuestas HTTP semánticas (RFC 7807) en la capa de entrada (API).
/// </summary>
public class ReglaDominioException : Exception
{
    /// <summary>
    /// Código legible que identifica la regla de negocio incumplida.
    /// </summary>
    public string CodigoError { get; }

    /// <summary>
    /// Inicializa una excepción de regla de negocio.
    /// </summary>
    /// <param name="mensaje">Mensaje descriptivo para el usuario o cliente API.</param>
    /// <param name="codigoError">Código identificador del error de dominio.</param>
    public ReglaDominioException(string mensaje, string codigoError = "violacion-regla-dominio")
        : base(mensaje)
    {
        CodigoError = codigoError;
    }
}
