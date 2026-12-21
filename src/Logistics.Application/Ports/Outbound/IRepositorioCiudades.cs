using Logistics.Domain.Entities;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para consulta del catálogo geográfico DANE de ciudades capitales.
/// </summary>
public interface IRepositorioCiudades
{
    /// <summary>Lista todas las ciudades configuradas en base de datos.</summary>
    Task<IReadOnlyList<Ciudad>> ListarTodasAsync(CancellationToken ct = default);

    /// <summary>
    /// Consulta en un solo lote (una única consulta a BD) las ciudades correspondientes a los códigos DANE indicados.
    /// </summary>
    Task<IReadOnlyDictionary<string, Ciudad>> ObtenerPorCodigosAsync(
        IReadOnlyCollection<string> codigosDane,
        CancellationToken ct = default);
}
