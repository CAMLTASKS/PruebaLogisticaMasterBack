using Logistics.Application.DTOs;
using Logistics.Domain.Entities;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para persistencia y consulta de envíos / remesas.
/// </summary>
public interface IRepositorioEnvios
{
    /// <summary>Registra un nuevo envío en la unidad de trabajo actual.</summary>
    Task AgregarAsync(Envio envio, CancellationToken ct = default);

    /// <summary>Obtiene el detalle completo de un envío y su factura por número de remesa.</summary>
    Task<EnvioRegistradoDto?> ObtenerDetallePorRemesaAsync(long numeroRemesa, CancellationToken ct = default);

    /// <summary>Obtiene la entidad de envío con seguimiento de cambios para actualización operativa.</summary>
    Task<Envio?> ObtenerPorRemesaParaActualizarAsync(long numeroRemesa, CancellationToken ct = default);

    /// <summary>Consulta paginada de envíos para la cuadrícula de reportes.</summary>
    Task<ResultadoPaginadoDto<ResumenEnvioDto>> ListarAsync(
        int pagina,
        int tamanoPagina,
        long? numeroRemesa,
        CancellationToken ct = default);
}
