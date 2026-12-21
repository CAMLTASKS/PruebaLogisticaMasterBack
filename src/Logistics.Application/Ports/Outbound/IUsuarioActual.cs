namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida para consultar el identificador y nombre del usuario autenticado actual.
/// </summary>
public interface IUsuarioActual
{
    /// <summary>Identificador único del usuario (claim <c>NameIdentifier</c>) o <c>system</c> si no hay contexto HTTP.</summary>
    string UsuarioId { get; }

    /// <summary>Nombre de usuario o nombre legible del actor actual.</summary>
    string NombreUsuario { get; }
}
