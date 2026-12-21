namespace Logistics.Domain.Exceptions;

/// <summary>
/// Se lanza cuando las credenciales de autenticación no coinciden con ningún usuario activo.
/// Mantiene un mensaje genérico para evitar enumeración de usuarios.
/// </summary>
public sealed class CredencialesInvalidasException : ReglaDominioException
{
    /// <summary>
    /// Inicializa la excepción con mensaje genérico de credenciales inválidas.
    /// </summary>
    public CredencialesInvalidasException()
        : base("Las credenciales proporcionadas son inválidas.", "credenciales-invalidas")
    {
    }
}
