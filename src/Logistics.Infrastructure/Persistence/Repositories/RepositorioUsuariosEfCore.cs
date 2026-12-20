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
}
