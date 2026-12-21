using Logistics.Application.DTOs;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.Ports.Outbound;
using Logistics.Application.Validators;

namespace Logistics.Application.UseCases.Consultas.ListarEnvios;

/// <summary>
/// Caso de uso de lectura paginada (Consulta) para la cuadrícula de trazabilidad y reimpresión de envíos (HU-05).
/// </summary>
public sealed class CasoUsoListarEnvios : ICasoUsoListarEnvios
{
    private readonly IValidadorEntrada<ConsultaEnviosDto> _validador;
    private readonly IRepositorioEnvios _repositorioEnvios;

    /// <summary>
    /// Inicializa la consulta paginada de envíos.
    /// </summary>
    public CasoUsoListarEnvios(
        IValidadorEntrada<ConsultaEnviosDto> validador,
        IRepositorioEnvios repositorioEnvios)
    {
        _validador = validador;
        _repositorioEnvios = repositorioEnvios;
    }

    /// <inheritdoc />
    public async Task<ResultadoPaginadoDto<ResumenEnvioDto>> EjecutarAsync(
        ConsultaEnviosDto consulta,
        CancellationToken ct = default)
    {
        _validador.ValidarOArrojar(consulta);

        return await _repositorioEnvios.ListarAsync(
            consulta.Paginacion.Pagina,
            consulta.Paginacion.TamanoPagina,
            consulta.NumeroRemesa,
            ct);
    }
}
