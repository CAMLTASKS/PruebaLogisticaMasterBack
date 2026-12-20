using Logistics.Application.DTOs;

namespace Logistics.Application.Ports.Inbound;

/// <summary>
/// Puerto de entrada (Escritura) para registrar un nuevo envío, liquidar tarifa y emitir su factura al remitente.
/// </summary>
public interface ICasoUsoCrearEnvio
{
    /// <summary>
    /// Valida, liquida en dominio y persiste transaccionalmente el envío con su consecutivo de remesa y factura.
    /// </summary>
    Task<EnvioRegistradoDto> EjecutarAsync(CrearEnvioSolicitudDto solicitud, CancellationToken ct = default);
}
