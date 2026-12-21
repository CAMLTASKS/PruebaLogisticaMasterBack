namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Puerto de salida criptográfico para verificación segura de contraseñas hasheadas (BCrypt).
/// </summary>
public interface IEncriptadorContrasena
{
    /// <summary>Verifica en tiempo constante si la contraseña coincide con el hash almacenado.</summary>
    bool Verificar(string contrasenaTextoPlano, string hashAlmacenado);

    /// <summary>Genera un hash seguro BCrypt (factor de costo 12) para una contraseña en texto plano.</summary>
    string GenerarHash(string contrasenaTextoPlano);
}
