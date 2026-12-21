namespace Logistics.Application.DTOs;

/// <summary>
/// Fila resumida para la cuadrícula de trazabilidad y reimpresión de envíos (HU-05).
/// </summary>
public sealed record ResumenEnvioDto(
    long NumeroRemesa,
    string CiudadOrigen,
    string DireccionOrigen,
    string CiudadDestino,
    string DireccionDestino,
    decimal PesoKg,
    decimal VolumenM3,
    decimal ValorDeclaradoCop,
    decimal TotalPagadoCop,
    DateTime FechaCreacionUtc,
    string EstadoLogistico = "Admitido");
