using Logistics.Application.DTOs;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.Ports.Outbound;
using Logistics.Application.Validators;
using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;

namespace Logistics.Application.UseCases.Comandos.AutenticarUsuario;

/// <summary>
/// Caso de uso de escritura/seguridad (Comando) para autenticación mediante BCrypt y emisión de JWT firmado.
/// </summary>
public sealed class CasoUsoAutenticarUsuario : ICasoUsoAutenticarUsuario
{
    private readonly IValidadorEntrada<AutenticarUsuarioSolicitudDto> _validador;
    private readonly IRepositorioUsuarios _repositorioUsuarios;
    private readonly IEncriptadorContrasena _encriptador;
    private readonly IGeneradorTokenJwt _generadorToken;

    /// <summary>
    /// Inicializa el comando de autenticación con sus puertos de salida de seguridad.
    /// </summary>
    public CasoUsoAutenticarUsuario(
        IValidadorEntrada<AutenticarUsuarioSolicitudDto> validador,
        IRepositorioUsuarios repositorioUsuarios,
        IEncriptadorContrasena encriptador,
        IGeneradorTokenJwt generadorToken)
    {
        _validador = validador;
        _repositorioUsuarios = repositorioUsuarios;
        _encriptador = encriptador;
        _generadorToken = generadorToken;
    }

    /// <inheritdoc />
    public async Task<UsuarioAutenticadoDto> EjecutarAsync(
        AutenticarUsuarioSolicitudDto solicitud,
        CancellationToken ct = default)
    {
        _validador.ValidarOArrojar(solicitud);

        string nombreUsuario = solicitud.NombreUsuario.Trim();
        Usuario? usuario = await _repositorioUsuarios.ObtenerPorNombreUsuarioAsync(nombreUsuario, ct);

        // Respuesta idéntica para usuario inexistente, inactivo o contraseña errónea (evita enumeración)
        if (usuario is null || !usuario.Activo || !_encriptador.Verificar(solicitud.Contrasena, usuario.ClaveHash))
            throw new CredencialesInvalidasException();

        TokenJwtGenerado tokenGenerado = _generadorToken.Generar(usuario);

        return new UsuarioAutenticadoDto(
            Token: tokenGenerado.Token,
            TipoToken: "Bearer",
            ExpiraEnUtc: tokenGenerado.ExpiraEnUtc,
            NombreUsuario: usuario.NombreUsuario,
            NombreCompleto: usuario.NombreCompleto,
            Rol: usuario.Rol);
    }
}
