namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para generación atómica y sin huecos del consecutivo de remesa (iniciando en 1000001).
/// Debe invocarse dentro de la transacción activa de <see cref="IUnidadTrabajo"/>.
/// </summary>
public interface IGeneradorConsecutivoRemesa
{
    /// <summary>Reserva y retorna el siguiente número consecutivo de remesa.</summary>
    Task<long> ObtenerSiguienteAsync(CancellationToken ct = default);
}
