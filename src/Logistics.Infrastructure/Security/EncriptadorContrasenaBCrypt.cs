using Logistics.Application.Ports.Outbound;

namespace Logistics.Infrastructure.Security;

/// <summary>
/// Adaptador criptográfico sin estado basado en BCrypt (factor de costo 12).
/// </summary>
public sealed class EncriptadorContrasenaBCrypt : IEncriptadorContrasena
{
    /// <inheritdoc />
    public bool Verificar(string contrasenaTextoPlano, string hashAlmacenado)
    {
        if (string.IsNullOrEmpty(contrasenaTextoPlano) || string.IsNullOrEmpty(hashAlmacenado))
            return false;

        return BCrypt.Net.BCrypt.Verify(contrasenaTextoPlano, hashAlmacenado);
    }

    /// <inheritdoc />
    public string GenerarHash(string contrasenaTextoPlano)
        => BCrypt.Net.BCrypt.HashPassword(contrasenaTextoPlano, workFactor: 12);
}
