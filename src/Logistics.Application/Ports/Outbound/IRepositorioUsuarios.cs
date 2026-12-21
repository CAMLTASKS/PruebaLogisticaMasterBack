using Logistics.Domain.Entities;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para consulta de usuarios autorizados.
/// </summary>
public interface IRepositorioUsuarios
{
    /// <summary>Busca un usuario por su nombre de usuario único.</summary>
    Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default);

    /// <summary>Lista todos los usuarios registrados ordenados por nombre.</summary>
    Task<IReadOnlyList<Usuario>> ListarTodosAsync(CancellationToken ct = default);

    /// <summary>Obtiene un usuario por su identificador único para actualización.</summary>
    Task<Usuario?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Verifica si ya existe un usuario con el mismo nombre de usuario o correo.</summary>
    Task<bool> ExisteUsuarioOCorreoAsync(string nombreUsuario, string correo, CancellationToken ct = default);

    /// <summary>Agrega un nuevo usuario a la unidad de trabajo.</summary>
    Task AgregarAsync(Usuario usuario, CancellationToken ct = default);
}
