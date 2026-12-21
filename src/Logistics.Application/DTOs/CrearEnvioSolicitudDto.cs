namespace Logistics.Application.DTOs;

/// <summary>
/// Contrato de entrada para registrar un envío.
/// Por seguridad (Zero-Trust / Anti Mass-Assignment), no acepta totales ni consecutivos enviados por el cliente.
/// </summary>
public sealed record CrearEnvioSolicitudDto(
    CrearParticipanteDto Remitente,
    CrearParticipanteDto Destinatario,
    decimal LargoM,
    decimal AnchoM,
    decimal AltoM,
    decimal PesoKg,
    decimal ValorDeclaradoCop);
