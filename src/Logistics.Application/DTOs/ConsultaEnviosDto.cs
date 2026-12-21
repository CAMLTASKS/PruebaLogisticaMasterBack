namespace Logistics.Application.DTOs;

/// <summary>
/// Parámetros de consulta de envíos compuestos por paginación independiente y filtros propios del dominio logístico.
/// </summary>
public sealed record ConsultaEnviosDto(
    ParametrosPaginacionDto Paginacion,
    long? NumeroRemesa = null);
