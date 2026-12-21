namespace Logistics.Application.DTOs;

/// <summary>
/// Parámetros genéricos e independientes de paginación reutilizables en cualquier consulta tabular.
/// </summary>
public sealed record ParametrosPaginacionDto(
    int Pagina = 1,
    int TamanoPagina = 20);
