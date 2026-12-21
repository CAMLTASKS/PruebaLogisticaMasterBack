namespace Logistics.Application.DTOs;

/// <summary>
/// Parámetro operativo o tarifario expuesto para administración.
/// </summary>
public sealed record ParametroTarifarioDto(
    string Clave,
    decimal ValorDecimal,
    string Descripcion,
    DateTime FechaActualizacionUtc);

/// <summary>
/// Solicitud para actualizar un parámetro tarifario en base de datos.
/// </summary>
public sealed record ActualizarParametroSolicitudDto(
    decimal ValorDecimal,
    string? Descripcion);

/// <summary>
/// Escala de valor declarado expuesta para administración.
/// </summary>
public sealed record RangoAdminDto(
    int Id,
    decimal MontoMinimoExclusivo,
    decimal MontoMaximoInclusivo,
    decimal TasaRecargo,
    bool Activo);

/// <summary>
/// Solicitud para actualizar la tasa y estado de una escala de valor declarado.
/// </summary>
public sealed record ActualizarRangoSolicitudDto(
    decimal TasaRecargo,
    bool Activo);

/// <summary>
/// Usuario operativo o coordinador expuesto para administración (sin hash de contraseña).
/// </summary>
public sealed record UsuarioAdminDto(
    Guid Id,
    string NombreUsuario,
    string Correo,
    string NombreCompleto,
    string Rol,
    bool Activo);

/// <summary>
/// Solicitud para crear un nuevo usuario operador o coordinador.
/// </summary>
public sealed record CrearUsuarioSolicitudDto(
    string NombreUsuario,
    string Correo,
    string Contrasena,
    string NombreCompleto,
    string Rol);

/// <summary>
/// Solicitud para actualizar el rol y estado de habilitación de un usuario.
/// </summary>
public sealed record ActualizarUsuarioEstadoSolicitudDto(
    string Rol,
    bool Activo);

/// <summary>
/// Registro inmutable de auditoría expuesto para consulta del coordinador.
/// </summary>
public sealed record RegistroAuditoriaDto(
    Guid Id,
    string UsuarioId,
    string NombreUsuario,
    string Entidad,
    string IdentificadorEntidad,
    string Accion,
    string? ValorAnterior,
    string ValorNuevo,
    DateTime FechaUtc);
