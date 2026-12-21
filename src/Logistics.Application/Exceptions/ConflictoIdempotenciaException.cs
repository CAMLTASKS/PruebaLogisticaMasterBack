namespace Logistics.Application.Exceptions;

/// <summary>
/// Excepción lanzada cuando una misma clave <c>Idempotency-Key</c> se reutiliza con un payload distinto.
/// </summary>
public sealed class ConflictoIdempotenciaException : Exception
{
    /// <summary>
    /// Inicializa la excepción de conflicto de idempotencia con el mensaje descriptivo.
    /// </summary>
    public ConflictoIdempotenciaException(string mensaje)
        : base(mensaje)
    {
    }
}
