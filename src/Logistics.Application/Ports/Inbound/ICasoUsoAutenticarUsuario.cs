using Logistics.Application.DTOs;

namespace Logistics.Application.Ports.Inbound;

/// <summary>
/// Puerto de entrada (Escritura/Seguridad) para autenticar credenciales y emitir un token JWT firmado.
/// </summary>
public interface ICasoUsoAutenticarUsuario
{
    /// <summary>
    /// Valida usuario y contraseña contra hash seguro y retorna el token JWT con sus claims.
    /// </summary>
    Task<UsuarioAutenticadoDto> EjecutarAsync(AutenticarUsuarioSolicitudDto solicitud, CancellationToken ct = default);
}
