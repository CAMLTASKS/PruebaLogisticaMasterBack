using Logistics.Application.DTOs;
using Logistics.Application.Ports.Inbound;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Api.Controllers.V1;

/// <summary>
/// Controlador v1 para consulta del catálogo geográfico DANE de ciudades capitales.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/cities")]
public sealed class CitiesController : ControllerBase
{
    private readonly ICasoUsoListarCiudades _casoUsoListarCiudades;

    /// <summary>
    /// Inicializa el controlador con el caso de uso de lectura de ciudades.
    /// </summary>
    public CitiesController(ICasoUsoListarCiudades casoUsoListarCiudades)
    {
        _casoUsoListarCiudades = casoUsoListarCiudades;
    }

    /// <summary>
    /// Lista todas las ciudades capitales DANE disponibles en la base de datos.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CiudadDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<CiudadDto>>> Listar(CancellationToken ct)
    {
        IReadOnlyList<CiudadDto> ciudades = await _casoUsoListarCiudades.EjecutarAsync(ct);
        return Ok(ciudades);
    }
}
