namespace Logistics.Application.DTOs;

/// <summary>
/// Datos completos de salida de un participante del envío para impresión de guía y factura.
/// </summary>
public sealed record DetalleParticipanteDto(
    string TipoDocumento,
    string NumeroDocumento,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string NombreCompleto,
    string CodigoCiudad,
    string NombreCiudad,
    string Direccion,
    string Telefono);
