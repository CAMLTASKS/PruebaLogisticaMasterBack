namespace Logistics.Application.DTOs;

/// <summary>
/// Datos de entrada de un participante del envío (remitente o destinatario).
/// </summary>
public sealed record CrearParticipanteDto(
    string TipoDocumento,
    string NumeroDocumento,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string CodigoCiudad,
    string Direccion,
    string Telefono);
