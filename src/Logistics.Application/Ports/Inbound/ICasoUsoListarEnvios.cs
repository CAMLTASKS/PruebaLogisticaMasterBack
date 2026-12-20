using Logistics.Application.DTOs;

namespace Logistics.Application.Ports.Inbound;

/// <summary>
/// Puerto de entrada (Lectura) para consultar el listado paginado de envíos registrados (reporte HU-05).
/// </summary>
public interface ICasoUsoListarEnvios
{
    /// <summary>
    /// Retorna los envíos registrados paginados y filtrables por número de remesa.
    /// </summary>
    Task<ResultadoPaginadoDto<ResumenEnvioDto>> EjecutarAsync(ConsultaEnviosDto consulta, CancellationToken ct = default);
}
