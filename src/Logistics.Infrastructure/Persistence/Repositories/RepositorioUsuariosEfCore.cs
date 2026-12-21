using Logistics.Application.Ports.Outbound;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

/// <summary>
/// Adaptador de salida EF Core para consulta de usuarios autorizados.
/// </summary>
public sealed class RepositorioUsuariosEfCore : IRepositorioUsuarios
{
    private readonly LogisticsDbContext _contexto;

    /// <summary>
    /// Inicializa el repositorio con el contexto de base de datos.
    /// </summary>
    public RepositorioUsuariosEfCore(LogisticsDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default)
        => _contexto.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, ct);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Usuario>> ListarTodosAsync(CancellationToken ct = default)
        => await _contexto.Usuarios
            .AsNoTracking()
            .OrderBy(u => u.NombreUsuario)
            .ToListAsync(ct);

    /// <inheritdoc />
    public Task<Usuario?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default)
        => _contexto.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);

    /// <inheritdoc />
    public Task<bool> ExisteUsuarioOCorreoAsync(string nombreUsuario, string correo, CancellationToken ct = default)
        => _contexto.Usuarios
            .AsNoTracking()
            .AnyAsync(u => u.NombreUsuario == nombreUsuario || u.Correo == correo, ct);

    /// <inheritdoc />
    public async Task AgregarAsync(Usuario usuario, CancellationToken ct = default)
        => await _contexto.Usuarios.AddAsync(usuario, ct);
}
