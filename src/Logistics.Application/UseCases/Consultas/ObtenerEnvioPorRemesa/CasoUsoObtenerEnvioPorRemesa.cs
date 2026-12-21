using Logistics.Application.DTOs;
using Logistics.Application.Exceptions;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.Ports.Outbound;
using Logistics.Domain.ValueObjects;

namespace Logistics.Application.UseCases.Consultas.ObtenerEnvioPorRemesa;

/// <summary>
/// Caso de uso de lectura (Consulta) para obtener el detalle completo de un envío y su factura por remesa.
/// </summary>
public sealed class CasoUsoObtenerEnvioPorRemesa : ICasoUsoObtenerEnvioPorRemesa
{
    private readonly IRepositorioEnvios _repositorioEnvios;

    /// <summary>
    /// Inicializa la consulta individual de remesa.
    /// </summary>
    public CasoUsoObtenerEnvioPorRemesa(IRepositorioEnvios repositorioEnvios)
    {
        _repositorioEnvios = repositorioEnvios;
    }

    /// <inheritdoc />
    public async Task<EnvioRegistradoDto> EjecutarAsync(long numeroRemesa, CancellationToken ct = default)
    {
        if (numeroRemesa < NumeroRemesa.ValorInicial)
        {
            throw new ValidacionEntradaException(new Dictionary<string, string[]>
            {
                ["numeroRemesa"] = [$"El número de remesa debe ser mayor o igual a {NumeroRemesa.ValorInicial}."]
            });
        }

        EnvioRegistradoDto? detalle = await _repositorioEnvios.ObtenerDetallePorRemesaAsync(numeroRemesa, ct);
        if (detalle is null)
            throw new RecursoNoEncontradoException($"No se encontró ningún envío registrado con la remesa {numeroRemesa}.");

        return detalle;
    }
}
