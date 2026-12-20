namespace Logistics.Application.DTOs;

/// <summary>
/// Comprobante de factura de venta emitido siempre a nombre del remitente.
/// </summary>
public sealed record FacturaVentaDto(
    string NumeroFactura,
    string TipoDocumentoPagador,
    string NumeroDocumentoPagador,
    string NombreCompletoPagador,
    string CodigoCiudadPagador,
    string NombreCiudadPagador,
    string DireccionPagador,
    string TelefonoPagador,
    decimal ValorBrutoCop,
    decimal CargoValorDeclaradoCop,
    decimal SubtotalCop,
    decimal ValorIvaCop,
    decimal ValorTotalCop,
    DateTime FechaEmisionUtc);
