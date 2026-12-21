using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Logistics.Application.Ports.Outbound;
using Logistics.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Logistics.Infrastructure.Security;

/// <summary>
/// Adaptador de generación de tokens JWT firmados con HMAC-SHA256 y claims estándar.
/// </summary>
public sealed class GeneradorTokenJwt : IGeneradorTokenJwt
{
    private readonly ConfiguracionJwt _configuracion;
    private readonly IRelojSistema _reloj;

    /// <summary>
    /// Inicializa el generador con opciones inmutables de JWT y reloj del sistema.
    /// </summary>
    public GeneradorTokenJwt(IOptions<ConfiguracionJwt> opciones, IRelojSistema reloj)
    {
        _configuracion = opciones.Value;
        _reloj = reloj;
    }

    /// <inheritdoc />
    public TokenJwtGenerado Generar(Usuario usuario)
    {
        byte[] bytesClave = Encoding.UTF8.GetBytes(_configuracion.ClaveSecreta);
        if (bytesClave.Length < 32)
            throw new InvalidOperationException("La clave secreta JWT debe tener al menos 32 bytes (256 bits).");

        SymmetricSecurityKey llaveSimetrica = new SymmetricSecurityKey(bytesClave);
        SigningCredentials credenciales = new SigningCredentials(llaveSimetrica, SecurityAlgorithms.HmacSha256);

        DateTime ahoraUtc = _reloj.UtcAhora;
        DateTime expiraEnUtc = ahoraUtc.AddMinutes(_configuracion.MinutosExpiracion);

        Claim[] claims =
        [
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, usuario.NombreUsuario),
            new Claim("role", usuario.Rol),
            new Claim(ClaimTypes.Role, usuario.Rol),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        ];

        JwtSecurityToken token = new JwtSecurityToken(
            issuer: _configuracion.Emisor,
            audience: _configuracion.Audiencia,
            claims: claims,
            notBefore: ahoraUtc,
            expires: expiraEnUtc,
            signingCredentials: credenciales);

        string tokenSerializado = new JwtSecurityTokenHandler().WriteToken(token);
        return new TokenJwtGenerado(tokenSerializado, expiraEnUtc);
    }
}
