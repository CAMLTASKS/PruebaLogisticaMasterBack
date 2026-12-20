using Logistics.Domain.Entities;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para consulta de usuarios autorizados.
/// </summary>
public interface IRepositorioUsuarios
{
    /// <summary>Busca un usuario por su nombre de usuario único.</summary>
    Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default);
}
