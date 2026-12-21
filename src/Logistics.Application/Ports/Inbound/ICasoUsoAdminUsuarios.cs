using Logistics.Application.DTOs;

namespace Logistics.Application.Ports.Inbound;

/// <summary>
/// Puerto de entrada para gestión administrativa de usuarios y roles.
/// </summary>
public interface ICasoUsoAdminUsuarios
{
    /// <summary>Lista los usuarios registrados en el sistema.</summary>
    Task<IReadOnlyList<UsuarioAdminDto>> ListarUsuariosAsync(CancellationToken ct = default);

    /// <summary>Crea un nuevo usuario con contraseña encriptada y rol asignado.</summary>
    Task<UsuarioAdminDto> CrearUsuarioAsync(CrearUsuarioSolicitudDto solicitud, CancellationToken ct = default);

    /// <summary>Actualiza el rol y el estado activo de un usuario existente.</summary>
    Task<UsuarioAdminDto> ActualizarEstadoRolAsync(Guid id, ActualizarUsuarioEstadoSolicitudDto solicitud, CancellationToken ct = default);
}
