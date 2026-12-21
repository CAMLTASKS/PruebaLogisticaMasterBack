using System.Text.RegularExpressions;
using Logistics.Application.DTOs;

namespace Logistics.Application.Validators;

/// <summary>
/// Validador estricto para creación de usuarios desde el módulo administrativo.
/// </summary>
public sealed partial class ValidadorCrearUsuario : IValidadorEntrada<CrearUsuarioSolicitudDto>
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, string[]> Validar(CrearUsuarioSolicitudDto instancia)
    {
        Dictionary<string, List<string>> errores = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        if (instancia is null)
        {
            errores["solicitud"] = ["El cuerpo de la solicitud es obligatorio."];
            return Convertir(errores);
        }

        if (string.IsNullOrWhiteSpace(instancia.NombreUsuario) || !RegexUsuario().IsMatch(instancia.NombreUsuario.Trim()))
            errores["nombreUsuario"] = ["El usuario debe tener entre 3 y 50 caracteres válidos (letras, números, . _ @ -)."];

        if (string.IsNullOrWhiteSpace(instancia.Correo) || !RegexCorreo().IsMatch(instancia.Correo.Trim()))
            errores["correo"] = ["El correo electrónico no tiene un formato válido."];

        if (string.IsNullOrWhiteSpace(instancia.Contrasena) || instancia.Contrasena.Length < 8 || instancia.Contrasena.Length > 100)
            errores["contrasena"] = ["La contraseña debe tener entre 8 y 100 caracteres."];

        if (string.IsNullOrWhiteSpace(instancia.NombreCompleto) || !RegexNombre().IsMatch(instancia.NombreCompleto.Trim()))
            errores["nombreCompleto"] = ["El nombre completo solo permite letras y espacios (3 a 150 caracteres)."];

        string rol = instancia.Rol?.Trim() ?? string.Empty;
        if (rol is not ("OperadorLogistico" or "CoordinadorLogistico"))
            errores["rol"] = ["El rol debe ser OperadorLogistico o CoordinadorLogistico."];

        return Convertir(errores);
    }

    private static IReadOnlyDictionary<string, string[]> Convertir(Dictionary<string, List<string>> errores)
        => errores.ToDictionary(kv => kv.Key, kv => kv.Value.ToArray(), StringComparer.OrdinalIgnoreCase);

    [GeneratedRegex("^[a-zA-Z0-9._@-]{3,50}$")]
    private static partial Regex RegexUsuario();

    [GeneratedRegex(@"^[^@\s<>]+@[^@\s<>]+\.[^@\s<>]+$")]
    private static partial Regex RegexCorreo();

    [GeneratedRegex(@"^[\p{L} ]{3,150}$")]
    private static partial Regex RegexNombre();
}
