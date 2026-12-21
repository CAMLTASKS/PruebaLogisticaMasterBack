namespace Logistics.Application.DTOs;

/// <summary>
/// Respuesta completa de un envío registrado con su número de remesa y factura asociada.
/// </summary>
public sealed record EnvioRegistradoDto(
    Guid EnvioId,
    long NumeroRemesa,
    DetalleParticipanteDto Remitente,
    DetalleParticipanteDto Destinatario,
    decimal LargoM,
    decimal AnchoM,
    decimal AltoM,
    decimal VolumenM3,
    decimal PesoKg,
    decimal ValorDeclaradoCop,
    LiquidacionDto Liquidacion,
    FacturaVentaDto Factura,
    DateTime FechaCreacionUtc,
    string EstadoLogistico = "Admitido",
    string? ObservacionSeguimiento = null);
