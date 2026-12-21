using Logistics.Domain.Entities;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para consultar y registrar claves <c>Idempotency-Key</c> en la creación de envíos.
/// </summary>
public interface IRepositorioIdempotencia
{
    /// <summary>Obtiene un registro de idempotencia existente por su clave única.</summary>
    Task<RegistroIdempotencia?> ObtenerPorClaveAsync(string clave, CancellationToken ct = default);

    /// <summary>Registra una nueva clave de idempotencia dentro de la transacción de creación.</summary>
    Task AgregarAsync(RegistroIdempotencia registro, CancellationToken ct = default);
}
