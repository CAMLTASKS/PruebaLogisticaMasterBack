using Logistics.Application.DTOs;

namespace Logistics.Application.Validators;

/// <summary>
/// Validador estricto para credenciales de autenticación.
/// Limita longitudes máximas y evita caracteres de control sin exponer contraseñas en mensajes de error.
/// </summary>
public sealed class ValidadorAutenticarUsuario : IValidadorEntrada<AutenticarUsuarioSolicitudDto>
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, string[]> Validar(AutenticarUsuarioSolicitudDto instancia)
    {
        Dictionary<string, string[]> errores = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (instancia is null)
        {
            errores["solicitud"] = ["Las credenciales son obligatorias."];
            return errores;
        }

        if (string.IsNullOrWhiteSpace(instancia.NombreUsuario))
            errores["nombreUsuario"] = ["El nombre de usuario es obligatorio."];
        else if (instancia.NombreUsuario.Trim().Length > 50 || instancia.NombreUsuario.Any(char.IsControl))
            errores["nombreUsuario"] = ["El nombre de usuario tiene un formato inválido."];

        if (string.IsNullOrWhiteSpace(instancia.Contrasena))
            errores["contrasena"] = ["La contraseña es obligatoria."];
        else if (instancia.Contrasena.Length > 128)
            errores["contrasena"] = ["La contraseña excede la longitud máxima permitida."];

        return errores;
    }
}
