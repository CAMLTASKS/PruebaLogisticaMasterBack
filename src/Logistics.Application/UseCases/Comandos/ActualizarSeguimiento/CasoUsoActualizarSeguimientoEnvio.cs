using Logistics.Application.DTOs;
using Logistics.Application.Exceptions;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.Ports.Outbound;
using Logistics.Application.Validators;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.ValueObjects;

namespace Logistics.Application.UseCases.Comandos.ActualizarSeguimiento;

/// <summary>
/// Caso de uso de escritura para actualizar el estado logístico y la dirección de destino de una remesa.
/// </summary>
public sealed class CasoUsoActualizarSeguimientoEnvio : ICasoUsoActualizarSeguimientoEnvio
{
    private readonly IRepositorioEnvios _repositorioEnvios;
    private readonly IUnidadTrabajo _unidadTrabajo;
    private readonly IRelojSistema _reloj;
    private readonly IValidadorEntrada<ActualizarSeguimientoSolicitudDto> _validador;

    /// <summary>
    /// Inicializa el caso de uso con sus puertos de salida y validador de entrada.
    /// </summary>
    public CasoUsoActualizarSeguimientoEnvio(
        IRepositorioEnvios repositorioEnvios,
        IUnidadTrabajo unidadTrabajo,
        IRelojSistema reloj,
        IValidadorEntrada<ActualizarSeguimientoSolicitudDto> validador)
    {
        _repositorioEnvios = repositorioEnvios;
        _unidadTrabajo = unidadTrabajo;
        _reloj = reloj;
        _validador = validador;
    }

    /// <inheritdoc />
    public async Task<EnvioRegistradoDto> EjecutarAsync(
        long numeroRemesa,
        ActualizarSeguimientoSolicitudDto solicitud,
        CancellationToken ct = default)
    {
        IReadOnlyDictionary<string, string[]> errores = _validador.Validar(solicitud);
        if (errores.Count > 0)
            throw new ValidacionEntradaException(errores);

        Envio? envio = await _repositorioEnvios.ObtenerPorRemesaParaActualizarAsync(numeroRemesa, ct);
        if (envio is null)
            throw new RecursoNoEncontradoException($"No se encontró ningún envío con el número de remesa {numeroRemesa}.");

        EstadoLogisticoEnvio nuevoEstado = Enum.Parse<EstadoLogisticoEnvio>(solicitud.EstadoLogistico.Trim(), ignoreCase: true);
        Direccion? nuevaDireccion = string.IsNullOrWhiteSpace(solicitud.NuevaDireccionDestino)
            ? null
            : Direccion.Crear(solicitud.NuevaDireccionDestino);

        envio.ActualizarSeguimiento(nuevoEstado, nuevaDireccion, solicitud.Observacion, _reloj.UtcAhora);
        await _unidadTrabajo.GuardarCambiosAsync(ct);

        EnvioRegistradoDto? actualizado = await _repositorioEnvios.ObtenerDetallePorRemesaAsync(numeroRemesa, ct);
        return actualizado!;
    }
}
