namespace Logistics.Application.DTOs;

/// <summary>
/// Contenedor genérico de resultados paginados para consultas de lectura.
/// </summary>
/// <typeparam name="T">Tipo de los elementos retornados en la página.</typeparam>
public sealed record ResultadoPaginadoDto<T>(
    IReadOnlyList<T> Elementos,
    int Pagina,
    int TamanoPagina,
    int TotalRegistros);
