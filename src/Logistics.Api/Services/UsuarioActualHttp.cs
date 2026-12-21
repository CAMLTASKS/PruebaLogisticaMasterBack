using System.Security.Claims;
using Logistics.Application.Ports.Outbound;

namespace Logistics.Api.Services;

/// <summary>
/// Adaptador HTTP para resolver el identificador (<c>ClaimTypes.NameIdentifier</c>) y nombre del usuario autenticado.
/// </summary>
public sealed class UsuarioActualHttp : IUsuarioActual
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// Inicializa el proveedor leyendo el contexto HTTP actual.
    /// </summary>
    public UsuarioActualHttp(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <inheritdoc />
    public string UsuarioId
    {
        get
        {
            ClaimsPrincipal? user = _httpContextAccessor.HttpContext?.User;
            string? id = user?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user?.FindFirstValue("sub");
            return string.IsNullOrWhiteSpace(id) ? "system" : id;
        }
    }

    /// <inheritdoc />
    public string NombreUsuario
    {
        get
        {
            ClaimsPrincipal? user = _httpContextAccessor.HttpContext?.User;
            string? nombre = user?.FindFirstValue(ClaimTypes.Name)
                ?? user?.FindFirstValue("unique_name")
                ?? user?.Identity?.Name;
            return string.IsNullOrWhiteSpace(nombre) ? "Sistema" : nombre;
        }
    }
}
