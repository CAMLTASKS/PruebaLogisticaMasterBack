using Logistics.Application.DTOs;

namespace Logistics.Application.Ports.Inbound;

/// <summary>
/// Puerto de entrada (Lectura) para consultar el catálogo de ciudades capitales DANE desde base de datos.
/// </summary>
public interface ICasoUsoListarCiudades
{
    /// <summary>
    /// Retorna todas las ciudades disponibles ordenadas alfabéticamente.
    /// </summary>
    Task<IReadOnlyList<CiudadDto>> EjecutarAsync(CancellationToken ct = default);
}
