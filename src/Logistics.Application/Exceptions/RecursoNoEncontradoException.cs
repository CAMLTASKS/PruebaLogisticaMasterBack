namespace Logistics.Application.Exceptions;

/// <summary>
/// Excepción lanzada cuando un recurso solicitado (ej. una remesa por número) no existe en el sistema.
/// Se traduce a HTTP 404 Not Found (ProblemDetails RFC 7807) en la capa API.
/// </summary>
public sealed class RecursoNoEncontradoException : Exception
{
    /// <summary>
    /// Inicializa la excepción con un mensaje descriptivo del recurso no encontrado.
    /// </summary>
    public RecursoNoEncontradoException(string mensaje)
        : base(mensaje)
    {
    }
}
