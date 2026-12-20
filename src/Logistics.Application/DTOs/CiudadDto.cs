namespace Logistics.Application.DTOs;

/// <summary>
/// Ciudad capital departamental con código DANE oficial.
/// </summary>
public sealed record CiudadDto(string Codigo, string Nombre, string Departamento);
