using Logistics.Domain.Entities;

namespace Logistics.Application.Ports.Outbound;

/// <summary>
/// Resultado de emisión de un token JWT firmado.
/// </summary>
public sealed record TokenJwtGenerado(string Token, DateTime ExpiraEnUtc);

/// <summary>
/// Puerto de salida para generación de tokens JWT firmados con claims de identidad y rol.
/// </summary>
public interface IGeneradorTokenJwt
{
    /// <summary>Emite un token JWT firmado para el usuario autenticado.</summary>
    TokenJwtGenerado Generar(Usuario usuario);
}
