using Logistics.Application.DTOs;
using Logistics.Application.Ports.Inbound;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Api.Controllers.V1;

/// <summary>
/// Controlador v1 de administración para parametrías tarifarias en vivo y gestión de usuarios.
/// Acceso exclusivo para Coordinadores Logísticos.
/// </summary>
[ApiController]
[Authorize(Roles = "CoordinadorLogistico,Administrator")]
[Route("api/v1/admin")]
public sealed class AdminController : ControllerBase
{
    private readonly ICasoUsoAdminParametrias _casoUsoParametrias;
    private readonly ICasoUsoAdminUsuarios _casoUsoUsuarios;

    /// <summary>
    /// Inicializa el controlador administrativo con los casos de uso de parametrías y usuarios.
    /// </summary>
    public AdminController(
        ICasoUsoAdminParametrias casoUsoParametrias,
        ICasoUsoAdminUsuarios casoUsoUsuarios)
    {
        _casoUsoParametrias = casoUsoParametrias;
        _casoUsoUsuarios = casoUsoUsuarios;
    }

    /// <summary>Lista todos los parámetros tarifarios y operativos vigentes.</summary>
    [HttpGet("parameters")]
    [ProducesResponseType<IReadOnlyList<ParametroTarifarioDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ParametroTarifarioDto>>> ListarParametros(CancellationToken ct)
        => Ok(await _casoUsoParametrias.ListarParametrosAsync(ct));

    /// <summary>Actualiza el valor de un parámetro tarifario en caliente.</summary>
    [HttpPut("parameters/{clave}")]
    [ProducesResponseType<ParametroTarifarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ParametroTarifarioDto>> ActualizarParametro(
        string clave,
        [FromBody] ActualizarParametroSolicitudDto solicitud,
        CancellationToken ct)
        => Ok(await _casoUsoParametrias.ActualizarParametroAsync(clave, solicitud, ct));

    /// <summary>Lista todas las escalas de valor declarado.</summary>
    [HttpGet("tiers")]
    [ProducesResponseType<IReadOnlyList<RangoAdminDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RangoAdminDto>>> ListarRangos(CancellationToken ct)
        => Ok(await _casoUsoParametrias.ListarRangosAsync(ct));

    /// <summary>Actualiza la tasa de recargo y estado de una escala de valor declarado.</summary>
    [HttpPut("tiers/{id:int}")]
    [ProducesResponseType<RangoAdminDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<RangoAdminDto>> ActualizarRango(
        int id,
        [FromBody] ActualizarRangoSolicitudDto solicitud,
        CancellationToken ct)
        => Ok(await _casoUsoParametrias.ActualizarRangoAsync(id, solicitud, ct));

    /// <summary>Lista todos los usuarios registrados en la plataforma.</summary>
    [HttpGet("users")]
    [ProducesResponseType<IReadOnlyList<UsuarioAdminDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UsuarioAdminDto>>> ListarUsuarios(CancellationToken ct)
        => Ok(await _casoUsoUsuarios.ListarUsuariosAsync(ct));

    /// <summary>Crea un nuevo usuario operador o coordinador con contraseña encriptada.</summary>
    [HttpPost("users")]
    [ProducesResponseType<UsuarioAdminDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioAdminDto>> CrearUsuario(
        [FromBody] CrearUsuarioSolicitudDto solicitud,
        CancellationToken ct)
    {
        UsuarioAdminDto creado = await _casoUsoUsuarios.CrearUsuarioAsync(solicitud, ct);
        return Created($"/api/v1/admin/users/{creado.Id}", creado);
    }

    /// <summary>Actualiza el rol operativo y estado de habilitación de un usuario.</summary>
    [HttpPatch("users/{id:guid}")]
    [ProducesResponseType<UsuarioAdminDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<UsuarioAdminDto>> ActualizarEstadoRol(
        Guid id,
        [FromBody] ActualizarUsuarioEstadoSolicitudDto solicitud,
        CancellationToken ct)
        => Ok(await _casoUsoUsuarios.ActualizarEstadoRolAsync(id, solicitud, ct));

    /// <summary>Consulta los registros recientes de la bitácora inmutable de auditoría.</summary>
    [HttpGet("audit-logs")]
    [ProducesResponseType<IReadOnlyList<RegistroAuditoriaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RegistroAuditoriaDto>>> ListarAuditoria(
        [FromQuery] int limite = 100,
        CancellationToken ct = default)
        => Ok(await _casoUsoParametrias.ListarAuditoriaAsync(limite, ct));
}
