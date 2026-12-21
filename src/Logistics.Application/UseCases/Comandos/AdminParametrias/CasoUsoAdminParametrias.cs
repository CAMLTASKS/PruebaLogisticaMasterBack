using System.Globalization;
using Logistics.Application.DTOs;
using Logistics.Application.Exceptions;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.Ports.Outbound;
using Logistics.Domain.Entities;

namespace Logistics.Application.UseCases.Comandos.AdminParametrias;

/// <summary>
/// Caso de uso para consulta y actualización en caliente de parámetros tarifarios y escalas en BD,
/// con registro inmutable en bitácora de auditoría.
/// </summary>
public sealed class CasoUsoAdminParametrias : ICasoUsoAdminParametrias
{
    private readonly IRepositorioConfiguracionTarifaria _repositorio;
    private readonly IRepositorioAuditoria _repositorioAuditoria;
    private readonly IUsuarioActual _usuarioActual;
    private readonly IUnidadTrabajo _unidadTrabajo;
    private readonly IRelojSistema _reloj;

    /// <summary>
    /// Inicializa el caso de uso de parametrías administrativas.
    /// </summary>
    public CasoUsoAdminParametrias(
        IRepositorioConfiguracionTarifaria repositorio,
        IRepositorioAuditoria repositorioAuditoria,
        IUsuarioActual usuarioActual,
        IUnidadTrabajo unidadTrabajo,
        IRelojSistema reloj)
    {
        _repositorio = repositorio;
        _repositorioAuditoria = repositorioAuditoria;
        _usuarioActual = usuarioActual;
        _unidadTrabajo = unidadTrabajo;
        _reloj = reloj;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ParametroTarifarioDto>> ListarParametrosAsync(CancellationToken ct = default)
    {
        IReadOnlyList<ParametroTarifario> lista = await _repositorio.ListarParametrosAsync(ct);
        return lista
            .Select(p => new ParametroTarifarioDto(p.Clave, p.ValorDecimal, p.Descripcion, p.FechaActualizacion))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<ParametroTarifarioDto> ActualizarParametroAsync(
        string clave,
        ActualizarParametroSolicitudDto solicitud,
        CancellationToken ct = default)
    {
        ParametroTarifario? parametro = await _repositorio.ObtenerParametroPorClaveAsync(clave, ct);
        if (parametro is null)
            throw new RecursoNoEncontradoException($"No se encontró el parámetro tarifario '{clave}'.");

        string valorAnterior = parametro.ValorDecimal.ToString(CultureInfo.InvariantCulture);
        DateTime ahoraUtc = _reloj.UtcAhora;
        parametro.Actualizar(solicitud.ValorDecimal, solicitud.Descripcion, ahoraUtc);

        RegistroAuditoria auditoria = RegistroAuditoria.Crear(
            _usuarioActual.UsuarioId,
            _usuarioActual.NombreUsuario,
            nameof(ParametroTarifario),
            parametro.Clave,
            "ACTUALIZACION_TARIFA",
            valorAnterior,
            parametro.ValorDecimal.ToString(CultureInfo.InvariantCulture),
            ahoraUtc);

        await _repositorioAuditoria.RegistrarAsync(auditoria, ct);
        await _unidadTrabajo.GuardarCambiosAsync(ct);

        return new ParametroTarifarioDto(
            parametro.Clave,
            parametro.ValorDecimal,
            parametro.Descripcion,
            parametro.FechaActualizacion);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RangoAdminDto>> ListarRangosAsync(CancellationToken ct = default)
    {
        IReadOnlyList<RangoValorDeclarado> rangos = await _repositorio.ListarRangosAsync(ct);
        return rangos
            .Select(r => new RangoAdminDto(r.Id, r.MontoMinimoExclusivo, r.MontoMaximoInclusivo, r.TasaRecargo, r.Activo))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<RangoAdminDto> ActualizarRangoAsync(
        int id,
        ActualizarRangoSolicitudDto solicitud,
        CancellationToken ct = default)
    {
        RangoValorDeclarado? rango = await _repositorio.ObtenerRangoPorIdAsync(id, ct);
        if (rango is null)
            throw new RecursoNoEncontradoException($"No se encontró la escala de valor declarado #{id}.");

        string valorAnterior = $"Tasa={rango.TasaRecargo.ToString(CultureInfo.InvariantCulture)};Activo={rango.Activo}";
        rango.Actualizar(solicitud.TasaRecargo, solicitud.Activo);
        string valorNuevo = $"Tasa={rango.TasaRecargo.ToString(CultureInfo.InvariantCulture)};Activo={rango.Activo}";

        RegistroAuditoria auditoria = RegistroAuditoria.Crear(
            _usuarioActual.UsuarioId,
            _usuarioActual.NombreUsuario,
            nameof(RangoValorDeclarado),
            rango.Id.ToString(CultureInfo.InvariantCulture),
            "ACTUALIZACION_ESCALA",
            valorAnterior,
            valorNuevo,
            _reloj.UtcAhora);

        await _repositorioAuditoria.RegistrarAsync(auditoria, ct);
        await _unidadTrabajo.GuardarCambiosAsync(ct);

        return new RangoAdminDto(
            rango.Id,
            rango.MontoMinimoExclusivo,
            rango.MontoMaximoInclusivo,
            rango.TasaRecargo,
            rango.Activo);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RegistroAuditoriaDto>> ListarAuditoriaAsync(int limite = 100, CancellationToken ct = default)
    {
        IReadOnlyList<RegistroAuditoria> registros = await _repositorioAuditoria.ListarRecientesAsync(limite, ct);
        return registros
            .Select(r => new RegistroAuditoriaDto(
                r.Id,
                r.UsuarioId,
                r.NombreUsuario,
                r.Entidad,
                r.IdentificadorEntidad,
                r.Accion,
                r.ValorAnterior,
                r.ValorNuevo,
                r.FechaUtc))
            .ToList();
    }
}
