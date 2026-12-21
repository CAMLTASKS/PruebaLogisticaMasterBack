namespace Logistics.Domain.Entities;

/// <summary>
/// Registro persistente de clave de idempotencia para evitar duplicación de remesas ante reintentos de red.
/// </summary>
public sealed class RegistroIdempotencia
{
    /// <summary>Clave única provista por el cliente en el encabezado Idempotency-Key.</summary>
    public string Clave { get; private set; } = string.Empty;

    /// <summary>Hash SHA-256 del payload de solicitud para detectar reutilización conflictiva.</summary>
    public string HashSolicitud { get; private set; } = string.Empty;

    /// <summary>Número de remesa generado en la operación original.</summary>
    public long NumeroRemesa { get; private set; }

    /// <summary>Respuesta JSON serializada de la operación original para retorno idempotente.</summary>
    public string RespuestaJson { get; private set; } = string.Empty;

    /// <summary>Fecha y hora UTC de creación del registro de idempotencia.</summary>
    public DateTime FechaCreacionUtc { get; private set; }

    /// <summary>Constructor privado requerido por EF Core.</summary>
    private RegistroIdempotencia()
    {
    }

    /// <summary>
    /// Crea un nuevo registro de idempotencia asociado a una remesa emitida.
    /// </summary>
    public static RegistroIdempotencia Crear(
        string clave,
        string hashSolicitud,
        long numeroRemesa,
        string respuestaJson,
        DateTime fechaCreacionUtc)
    {
        return new RegistroIdempotencia
        {
            Clave = clave.Trim(),
            HashSolicitud = hashSolicitud,
            NumeroRemesa = numeroRemesa,
            RespuestaJson = respuestaJson,
            FechaCreacionUtc = fechaCreacionUtc
        };
    }
}
