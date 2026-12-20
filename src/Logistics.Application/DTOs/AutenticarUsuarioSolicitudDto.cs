namespace Logistics.Application.DTOs;

/// <summary>
/// Solicitud de inicio de sesión para emisión de token JWT.
/// </summary>
public sealed record AutenticarUsuarioSolicitudDto(string NombreUsuario, string Contrasena);
