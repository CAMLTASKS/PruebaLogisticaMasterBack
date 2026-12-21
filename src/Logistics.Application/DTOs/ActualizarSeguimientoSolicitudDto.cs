namespace Logistics.Application.DTOs;

/// <summary>
/// Contrato de entrada para actualizar el estado logístico y/o la dirección de destino de una remesa.
/// </summary>
public sealed record ActualizarSeguimientoSolicitudDto(
    string EstadoLogistico,
    string? NuevaDireccionDestino,
    string? Observacion);
