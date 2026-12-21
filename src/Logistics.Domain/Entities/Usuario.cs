using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.Entities;

/// <summary>
/// Entidad que representa un usuario operador o administrador autorizado para autenticarse vía JWT.
/// </summary>
public sealed class Usuario : EntidadBase
{
    /// <summary>Nombre de usuario único para inicio de sesión.</summary>
    public string NombreUsuario { get; private set; } = string.Empty;

    /// <summary>Correo electrónico corporativo único.</summary>
    public string Correo { get; private set; } = string.Empty;

    /// <summary>Contraseña encriptada mediante hash seguro (BCrypt).</summary>
    public string ClaveHash { get; private set; } = string.Empty;

    /// <summary>Nombre completo del operador o coordinador.</summary>
    public string NombreCompleto { get; private set; } = string.Empty;

    /// <summary>Rol asignado para autorización en los claims del JWT.</summary>
    public string Rol { get; private set; } = string.Empty;

    /// <summary>Indica si el usuario se encuentra habilitado para operar.</summary>
    public bool Activo { get; private set; }

    private Usuario()
    {
    }

    /// <summary>
    /// Inicializa un usuario validando sus datos de acceso y rol.
    /// </summary>
    public Usuario(
        Guid id,
        string nombreUsuario,
        string correo,
        string claveHash,
        string nombreCompleto,
        string rol,
        bool activo = true) : base(id)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new ReglaDominioException("El nombre de usuario es obligatorio.", "usuario-invalido");
        if (string.IsNullOrWhiteSpace(correo))
            throw new ReglaDominioException("El correo electrónico es obligatorio.", "usuario-invalido");
        if (string.IsNullOrWhiteSpace(claveHash))
            throw new ReglaDominioException("El hash de contraseña es obligatorio.", "usuario-invalido");
        if (string.IsNullOrWhiteSpace(nombreCompleto))
            throw new ReglaDominioException("El nombre completo es obligatorio.", "usuario-invalido");
        if (string.IsNullOrWhiteSpace(rol))
            throw new ReglaDominioException("El rol del usuario es obligatorio.", "usuario-invalido");

        NombreUsuario = nombreUsuario.Trim();
        Correo = correo.Trim();
        ClaveHash = claveHash;
        NombreCompleto = nombreCompleto.Trim();
        Rol = rol.Trim();
        Activo = activo;
    }

    /// <summary>
    /// Actualiza el rol operativo y el estado de habilitación del usuario.
    /// </summary>
    public void ActualizarRolYEstado(string nuevoRol, bool activo)
    {
        if (string.IsNullOrWhiteSpace(nuevoRol))
            throw new ReglaDominioException("El rol del usuario es obligatorio.", "usuario-rol-invalido");

        string rolNormalizado = nuevoRol.Trim();
        if (rolNormalizado is not ("OperadorLogistico" or "CoordinadorLogistico" or "Administrator"))
            throw new ReglaDominioException("El rol debe ser OperadorLogistico o CoordinadorLogistico.", "usuario-rol-invalido");

        Rol = rolNormalizado;
        Activo = activo;
    }
}
