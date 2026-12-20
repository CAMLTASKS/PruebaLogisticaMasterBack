using Logistics.Application.DTOs;
using Logistics.Application.Ports.Inbound;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Api.Controllers.V1;

/// <summary>
/// Controlador v1 para admisión, consulta paginada y reimpresión de envíos / remesas.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/shipments")]
public sealed class ShipmentsController : ControllerBase
{
    private readonly ICasoUsoCrearEnvio _casoUsoCrearEnvio;
    private readonly ICasoUsoListarEnvios _casoUsoListarEnvios;
    private readonly ICasoUsoObtenerEnvioPorRemesa _casoUsoObtenerPorRemesa;

    /// <summary>
    /// Inicializa el controlador con los puertos de entrada independientes de escritura y lectura.
    /// </summary>
    public ShipmentsController(
        ICasoUsoCrearEnvio casoUsoCrearEnvio,
        ICasoUsoListarEnvios casoUsoListarEnvios,
        ICasoUsoObtenerEnvioPorRemesa casoUsoObtenerPorRemesa)
    {
        _casoUsoCrearEnvio = casoUsoCrearEnvio;
        _casoUsoListarEnvios = casoUsoListarEnvios;
        _casoUsoObtenerPorRemesa = casoUsoObtenerPorRemesa;
    }

    /// <summary>
    /// Registra un nuevo envío, recalcula la liquidación en dominio, asigna consecutivo de remesa y emite factura al remitente.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<EnvioRegistradoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<EnvioRegistradoDto>> Crear(
        [FromBody] CrearEnvioSolicitudDto solicitud,
        CancellationToken ct)
    {
        EnvioRegistradoDto creado = await _casoUsoCrearEnvio.EjecutarAsync(solicitud, ct);
        return CreatedAtAction(nameof(ObtenerPorRemesa), new { numeroRemesa = creado.NumeroRemesa }, creado);
    }

    /// <summary>
    /// Consulta el listado paginado de envíos registrados para el módulo de reportes (HU-05).
    /// </summary>
    [HttpGet]
    [ProducesResponseType<ResultadoPaginadoDto<ResumenEnvioDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ResultadoPaginadoDto<ResumenEnvioDto>>> Listar(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        [FromQuery] long? numeroRemesa = null,
        CancellationToken ct = default)
    {
        ConsultaEnviosDto consulta = new ConsultaEnviosDto(
            new ParametrosPaginacionDto(pagina, tamanoPagina),
            numeroRemesa);

        ResultadoPaginadoDto<ResumenEnvioDto> resultado = await _casoUsoListarEnvios.EjecutarAsync(consulta, ct);
        return Ok(resultado);
    }

    /// <summary>
    /// Obtiene el detalle completo de un envío y su factura asociada por número de remesa.
    /// </summary>
    [HttpGet("{numeroRemesa:long}")]
    [ProducesResponseType<EnvioRegistradoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnvioRegistradoDto>> ObtenerPorRemesa(
        long numeroRemesa,
        CancellationToken ct)
    {
        EnvioRegistradoDto detalle = await _casoUsoObtenerPorRemesa.EjecutarAsync(numeroRemesa, ct);
        return Ok(detalle);
    }
}
