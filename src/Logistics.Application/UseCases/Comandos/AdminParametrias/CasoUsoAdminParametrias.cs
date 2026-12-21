using Logistics.Application.DTOs;
using Logistics.Application.Exceptions;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.Ports.Outbound;
using Logistics.Domain.Entities;

namespace Logistics.Application.UseCases.Comandos.AdminParametrias;

/// <summary>
/// Caso de uso para consulta y actualización en caliente de parámetros tarifarios y escalas en BD.
/// </summary>
public sealed class CasoUsoAdminParametrias : ICasoUsoAdminParametrias
{
    private readonly IRepositorioConfiguracionTarifaria _repositorio;
    private readonly IUnidadTrabajo _unidadTrabajo;
    private readonly IRelojSistema _reloj;

    /// <summary>
    /// Inicializa el caso de uso de parametrías administrativas.
    /// </summary>
    public CasoUsoAdminParametrias(
        IRepositorioConfiguracionTarifaria repositorio,
        IUnidadTrabajo unidadTrabajo,
        IRelojSistema reloj)
    {
        _repositorio = repositorio;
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

        parametro.Actualizar(solicitud.ValorDecimal, solicitud.Descripcion, _reloj.UtcAhora);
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

        rango.Actualizar(solicitud.TasaRecargo, solicitud.Activo);
        await _unidadTrabajo.GuardarCambiosAsync(ct);

        return new RangoAdminDto(
            rango.Id,
            rango.MontoMinimoExclusivo,
            rango.MontoMaximoInclusivo,
            rango.TasaRecargo,
            rango.Activo);
    }
}
