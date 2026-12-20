namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida criptográfico para verificación segura de contraseñas hasheadas (BCrypt).
/// </summary>
public interface IEncriptadorContrasena
{
    /// <summary>Verifica en tiempo constante si la contraseña coincide con el hash almacenado.</summary>
    bool Verificar(string contrasenaTextoPlano, string hashAlmacenado);
}
