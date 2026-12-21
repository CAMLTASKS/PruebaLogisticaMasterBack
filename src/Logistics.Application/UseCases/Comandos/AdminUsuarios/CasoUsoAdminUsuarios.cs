using Logistics.Application.DTOs;
using Logistics.Application.Exceptions;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.Ports.Outbound;
using Logistics.Application.Validators;
using Logistics.Domain.Entities;

namespace Logistics.Application.UseCases.Comandos.AdminUsuarios;

/// <summary>
/// Caso de uso para administración de usuarios operadores y coordinadores.
/// </summary>
public sealed class CasoUsoAdminUsuarios : ICasoUsoAdminUsuarios
{
    private readonly IRepositorioUsuarios _repositorioUsuarios;
    private readonly IEncriptadorContrasena _encriptador;
    private readonly IUnidadTrabajo _unidadTrabajo;
    private readonly IValidadorEntrada<CrearUsuarioSolicitudDto> _validador;

    /// <summary>
    /// Inicializa el caso de uso de administración de usuarios.
    /// </summary>
    public CasoUsoAdminUsuarios(
        IRepositorioUsuarios repositorioUsuarios,
        IEncriptadorContrasena encriptador,
        IUnidadTrabajo unidadTrabajo,
        IValidadorEntrada<CrearUsuarioSolicitudDto> validador)
    {
        _repositorioUsuarios = repositorioUsuarios;
        _encriptador = encriptador;
        _unidadTrabajo = unidadTrabajo;
        _validador = validador;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<UsuarioAdminDto>> ListarUsuariosAsync(CancellationToken ct = default)
    {
        IReadOnlyList<Usuario> usuarios = await _repositorioUsuarios.ListarTodosAsync(ct);
        return usuarios
            .Select(u => new UsuarioAdminDto(u.Id, u.NombreUsuario, u.Correo, u.NombreCompleto, u.Rol, u.Activo))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<UsuarioAdminDto> CrearUsuarioAsync(CrearUsuarioSolicitudDto solicitud, CancellationToken ct = default)
    {
        IReadOnlyDictionary<string, string[]> errores = _validador.Validar(solicitud);
        if (errores.Count > 0)
            throw new ValidacionEntradaException(errores);

        string nombreUsuario = solicitud.NombreUsuario.Trim();
        string correo = solicitud.Correo.Trim();

        bool yaExiste = await _repositorioUsuarios.ExisteUsuarioOCorreoAsync(nombreUsuario, correo, ct);
        if (yaExiste)
        {
            throw new ValidacionEntradaException(new Dictionary<string, string[]>
            {
                ["nombreUsuario"] = ["Ya existe un usuario registrado con ese nombre de usuario o correo electrónico."]
            });
        }

        string hash = _encriptador.GenerarHash(solicitud.Contrasena);
        Usuario nuevo = new Usuario(
            Guid.NewGuid(),
            nombreUsuario,
            correo,
            hash,
            solicitud.NombreCompleto.Trim(),
            solicitud.Rol.Trim(),
            activo: true);

        await _repositorioUsuarios.AgregarAsync(nuevo, ct);
        await _unidadTrabajo.GuardarCambiosAsync(ct);

        return new UsuarioAdminDto(
            nuevo.Id,
            nuevo.NombreUsuario,
            nuevo.Correo,
            nuevo.NombreCompleto,
            nuevo.Rol,
            nuevo.Activo);
    }

    /// <inheritdoc />
    public async Task<UsuarioAdminDto> ActualizarEstadoRolAsync(
        Guid id,
        ActualizarUsuarioEstadoSolicitudDto solicitud,
        CancellationToken ct = default)
    {
        Usuario? usuario = await _repositorioUsuarios.ObtenerPorIdAsync(id, ct);
        if (usuario is null)
            throw new RecursoNoEncontradoException($"No se encontró el usuario con identificador '{id}'.");

        usuario.ActualizarRolYEstado(solicitud.Rol, solicitud.Activo);
        await _unidadTrabajo.GuardarCambiosAsync(ct);

        return new UsuarioAdminDto(
            usuario.Id,
            usuario.NombreUsuario,
            usuario.Correo,
            usuario.NombreCompleto,
            usuario.Rol,
            usuario.Activo);
    }
}
