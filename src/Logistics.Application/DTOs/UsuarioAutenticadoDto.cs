namespace Logistics.Application.DTOs;

/// <summary>
/// Respuesta exitosa de autenticación con token JWT Bearer.
/// </summary>
public sealed record UsuarioAutenticadoDto(
    string Token,
    string TipoToken,
    DateTime ExpiraEnUtc,
    string NombreUsuario,
    string NombreCompleto,
    string Rol);
