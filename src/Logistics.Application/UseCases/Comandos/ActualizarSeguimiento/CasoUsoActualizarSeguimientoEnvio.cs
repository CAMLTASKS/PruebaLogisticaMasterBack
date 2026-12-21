using System.Globalization;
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
/// Caso de uso de escritura para actualizar el estado logístico y la dirección de destino de una remesa,
/// con registro en bitácora de auditoría y notificación en tiempo real.
/// </summary>
public sealed class CasoUsoActualizarSeguimientoEnvio : ICasoUsoActualizarSeguimientoEnvio
{
    private readonly IRepositorioEnvios _repositorioEnvios;
    private readonly IRepositorioAuditoria _repositorioAuditoria;
    private readonly IUsuarioActual _usuarioActual;
    private readonly INotificadorTracking _notificadorTracking;
    private readonly IUnidadTrabajo _unidadTrabajo;
    private readonly IRelojSistema _reloj;
    private readonly IValidadorEntrada<ActualizarSeguimientoSolicitudDto> _validador;

    /// <summary>
    /// Inicializa el caso de uso con sus puertos de salida y validador de entrada.
    /// </summary>
    public CasoUsoActualizarSeguimientoEnvio(
        IRepositorioEnvios repositorioEnvios,
        IRepositorioAuditoria repositorioAuditoria,
        IUsuarioActual usuarioActual,
        INotificadorTracking notificadorTracking,
        IUnidadTrabajo unidadTrabajo,
        IRelojSistema reloj,
        IValidadorEntrada<ActualizarSeguimientoSolicitudDto> validador)
    {
        _repositorioEnvios = repositorioEnvios;
        _repositorioAuditoria = repositorioAuditoria;
        _usuarioActual = usuarioActual;
        _notificadorTracking = notificadorTracking;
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

        string valorAnterior = $"Estado={envio.EstadoLogistico};Direccion={envio.Destinatario.Direccion.Valor}";
        DateTime ahoraUtc = _reloj.UtcAhora;

        EstadoLogisticoEnvio nuevoEstado = Enum.Parse<EstadoLogisticoEnvio>(solicitud.EstadoLogistico.Trim(), ignoreCase: true);
        Direccion? nuevaDireccion = string.IsNullOrWhiteSpace(solicitud.NuevaDireccionDestino)
            ? null
            : Direccion.Crear(solicitud.NuevaDireccionDestino);

        envio.ActualizarSeguimiento(nuevoEstado, nuevaDireccion, solicitud.Observacion, ahoraUtc);
        string valorNuevo = $"Estado={envio.EstadoLogistico};Direccion={envio.Destinatario.Direccion.Valor}";

        RegistroAuditoria auditoria = RegistroAuditoria.Crear(
            _usuarioActual.UsuarioId,
            _usuarioActual.NombreUsuario,
            nameof(Envio),
            numeroRemesa.ToString(CultureInfo.InvariantCulture),
            "ACTUALIZACION_SEGUIMIENTO",
            valorAnterior,
            valorNuevo,
            ahoraUtc);

        await _repositorioAuditoria.RegistrarAsync(auditoria, ct);
        await _unidadTrabajo.GuardarCambiosAsync(ct);

        EnvioRegistradoDto? actualizado = await _repositorioEnvios.ObtenerDetallePorRemesaAsync(numeroRemesa, ct);
        if (actualizado is not null)
        {
            await _notificadorTracking.NotificarSeguimientoActualizadoAsync(actualizado, ct);
        }

        return actualizado!;
    }
}
