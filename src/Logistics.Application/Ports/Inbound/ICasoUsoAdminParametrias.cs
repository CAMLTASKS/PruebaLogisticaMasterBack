using Logistics.Application.DTOs;

namespace Logistics.Application.Ports.Inbound;

/// <summary>
/// Puerto de entrada para administración de parámetros tarifarios y escalas de valor declarado.
/// </summary>
public interface ICasoUsoAdminParametrias
{
    /// <summary>Lista todos los parámetros tarifarios vigentes en base de datos.</summary>
    Task<IReadOnlyList<ParametroTarifarioDto>> ListarParametrosAsync(CancellationToken ct = default);

    /// <summary>Actualiza el valor de un parámetro tarifario por su clave.</summary>
    Task<ParametroTarifarioDto> ActualizarParametroAsync(string clave, ActualizarParametroSolicitudDto solicitud, CancellationToken ct = default);

    /// <summary>Lista todas las escalas de valor declarado.</summary>
    Task<IReadOnlyList<RangoAdminDto>> ListarRangosAsync(CancellationToken ct = default);

    /// <summary>Actualiza tasa y estado de una escala de valor declarado.</summary>
    Task<RangoAdminDto> ActualizarRangoAsync(int id, ActualizarRangoSolicitudDto solicitud, CancellationToken ct = default);

    /// <summary>Lista los registros recientes de la bitácora inmutable de auditoría.</summary>
    Task<IReadOnlyList<RegistroAuditoriaDto>> ListarAuditoriaAsync(int limite = 100, CancellationToken ct = default);
}
