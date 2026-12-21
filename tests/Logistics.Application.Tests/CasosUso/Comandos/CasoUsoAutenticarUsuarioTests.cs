using Logistics.Application.DTOs;
using Logistics.Application.Exceptions;
using Logistics.Application.Ports.Outbound;
using Logistics.Application.UseCases.Comandos.AutenticarUsuario;
using Logistics.Application.Validators;
using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;

namespace Logistics.Application.Tests.CasosUso.Comandos;

/// <summary>
/// Pruebas unitarias de seguridad y autenticación JWT en el caso de uso de login.
/// </summary>
public class CasoUsoAutenticarUsuarioTests
{
    [Fact]
    public async Task EjecutarAsync_DebeRetornarTokenJwt_CuandoCredencialesSonValidas()
    {
        Usuario usuario = new Usuario(
            Guid.NewGuid(),
            "admin.logistica",
            "operaciones@interrapidisimo.com",
            "HASH_VALIDO",
            "Coordinador de Admisión Logística",
            "Administrator",
            activo: true);

        CasoUsoAutenticarUsuario casoUso = new CasoUsoAutenticarUsuario(
            new ValidadorAutenticarUsuario(),
            new FakeRepositorioUsuarios(usuario),
            new FakeEncriptador("Admision2026*", "HASH_VALIDO"),
            new FakeGeneradorToken());

        UsuarioAutenticadoDto respuesta = await casoUso.EjecutarAsync(new AutenticarUsuarioSolicitudDto("admin.logistica", "Admision2026*"));

        Assert.Equal("JWT_SIMULADO", respuesta.Token);
        Assert.Equal("Bearer", respuesta.TipoToken);
        Assert.Equal("admin.logistica", respuesta.NombreUsuario);
        Assert.Equal("Administrator", respuesta.Rol);
    }

    [Theory]
    [InlineData("usuario.no.existe", "Admision2026*", true)]
    [InlineData("admin.logistica", "ClaveIncorrecta", true)]
    [InlineData("admin.logistica", "Admision2026*", false)]
    public async Task EjecutarAsync_DebeLanzarCredencialesInvalidasGenerica_AnteCualquierFalloDeAcceso(
        string nombreUsuario,
        string contrasena,
        bool usuarioActivo)
    {
        Usuario usuario = new Usuario(
            Guid.NewGuid(),
            "admin.logistica",
            "operaciones@interrapidisimo.com",
            "HASH_VALIDO",
            "Coordinador de Admisión Logística",
            "Administrator",
            activo: usuarioActivo);

        CasoUsoAutenticarUsuario casoUso = new CasoUsoAutenticarUsuario(
            new ValidadorAutenticarUsuario(),
            new FakeRepositorioUsuarios(usuario),
            new FakeEncriptador("Admision2026*", "HASH_VALIDO"),
            new FakeGeneradorToken());

        await Assert.ThrowsAsync<CredencialesInvalidasException>(() =>
            casoUso.EjecutarAsync(new AutenticarUsuarioSolicitudDto(nombreUsuario, contrasena)));
    }

    [Theory]
    [InlineData("", "Admision2026*")]
    [InlineData("admin.logistica", "")]
    public async Task EjecutarAsync_DebeRechazarCredencialesVacias(string nombreUsuario, string contrasena)
    {
        CasoUsoAutenticarUsuario casoUso = new CasoUsoAutenticarUsuario(
            new ValidadorAutenticarUsuario(),
            new FakeRepositorioUsuarios(null),
            new FakeEncriptador("Admision2026*", "HASH_VALIDO"),
            new FakeGeneradorToken());

        await Assert.ThrowsAsync<ValidacionEntradaException>(() =>
            casoUso.EjecutarAsync(new AutenticarUsuarioSolicitudDto(nombreUsuario, contrasena)));
    }

    private sealed class FakeRepositorioUsuarios(Usuario? usuario) : IRepositorioUsuarios
    {
        public Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default)
            => Task.FromResult(usuario is not null && usuario.NombreUsuario == nombreUsuario ? usuario : null);
        public Task<IReadOnlyList<Usuario>> ListarTodosAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Usuario>>(usuario is not null ? [usuario] : []);
        public Task<Usuario?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default)
            => Task.FromResult(usuario is not null && usuario.Id == id ? usuario : null);
        public Task<bool> ExisteUsuarioOCorreoAsync(string nombreUsuario, string correo, CancellationToken ct = default)
            => Task.FromResult(false);
        public Task AgregarAsync(Usuario nuevoUsuario, CancellationToken ct = default)
            => Task.CompletedTask;
    }

    private sealed class FakeEncriptador(string esperada, string hashEsperado) : IEncriptadorContrasena
    {
        public bool Verificar(string contrasenaTextoPlano, string hashAlmacenado)
            => contrasenaTextoPlano == esperada && hashAlmacenado == hashEsperado;
        public string GenerarHash(string contrasenaTextoPlano) => hashEsperado;
    }

    private sealed class FakeGeneradorToken : IGeneradorTokenJwt
    {
        public TokenJwtGenerado Generar(Usuario usuario)
            => new("JWT_SIMULADO", new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc));
    }
}
