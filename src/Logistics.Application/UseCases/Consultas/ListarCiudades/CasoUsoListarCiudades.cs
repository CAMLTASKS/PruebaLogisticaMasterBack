using Logistics.Application.DTOs;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.Ports.Outbound;

namespace Logistics.Application.UseCases.Consultas.ListarCiudades;

/// <summary>
/// Caso de uso de lectura (Consulta) para obtener el catálogo de ciudades capitales DANE desde base de datos.
/// </summary>
public sealed class CasoUsoListarCiudades : ICasoUsoListarCiudades
{
    private readonly IRepositorioCiudades _repositorioCiudades;

    /// <summary>
    /// Inicializa la consulta del catálogo de ciudades.
    /// </summary>
    public CasoUsoListarCiudades(IRepositorioCiudades repositorioCiudades)
    {
        _repositorioCiudades = repositorioCiudades;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CiudadDto>> EjecutarAsync(CancellationToken ct = default)
    {
        IReadOnlyList<Domain.Entities.Ciudad> ciudades = await _repositorioCiudades.ListarTodasAsync(ct);

        return ciudades
            .OrderBy(c => c.Nombre, StringComparer.OrdinalIgnoreCase)
            .Select(c => new CiudadDto(c.Codigo, c.Nombre, c.Departamento))
            .ToList();
    }
}
