using Logistics.Application.DTOs;
using Logistics.Application.Ports.Inbound;
using Logistics.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Logistics.Api.Controllers.V1;

/// <summary>
/// Controlador v1 de autenticación y emisión de tokens JWT Bearer.
/// </summary>
[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly ICasoUsoAutenticarUsuario _casoUsoAutenticar;

    /// <summary>
    /// Inicializa el controlador con el caso de uso de autenticación.
    /// </summary>
    public AuthController(ICasoUsoAutenticarUsuario casoUsoAutenticar)
    {
        _casoUsoAutenticar = casoUsoAutenticar;
    }

    /// <summary>
    /// Autentica las credenciales del usuario y retorna un token JWT firmado.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(ExtensionesApi.PoliticaRateLimitLogin)]
    [ProducesResponseType<UsuarioAutenticadoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<UsuarioAutenticadoDto>> IniciarSesion(
        [FromBody] AutenticarUsuarioSolicitudDto solicitud,
        CancellationToken ct)
    {
        UsuarioAutenticadoDto resultado = await _casoUsoAutenticar.EjecutarAsync(solicitud, ct);
        return Ok(resultado);
    }
}
