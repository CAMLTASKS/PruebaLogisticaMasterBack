using Logistics.Application.DTOs;
using Logistics.Application.Ports.Inbound;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Api.Controllers.V1;

/// <summary>
/// Controlador v1 para consulta viva de parámetros y rangos tarifarios desde base de datos.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/pricing")]
public sealed class PricingController : ControllerBase
{
    private readonly ICasoUsoObtenerConfiguracionTarifaria _casoUsoTarifas;

    /// <summary>
    /// Inicializa el controlador con el caso de uso de lectura tarifaria.
    /// </summary>
    public PricingController(ICasoUsoObtenerConfiguracionTarifaria casoUsoTarifas)
    {
        _casoUsoTarifas = casoUsoTarifas;
    }

    /// <summary>
    /// Retorna los parámetros y rangos vigentes de liquidación directamente desde MySQL.
    /// </summary>
    [HttpGet("configuration")]
    [ProducesResponseType<ConfiguracionTarifariaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ConfiguracionTarifariaDto>> ObtenerConfiguracion(CancellationToken ct)
    {
        ConfiguracionTarifariaDto configuracion = await _casoUsoTarifas.EjecutarAsync(ct);
        return Ok(configuracion);
    }
}
