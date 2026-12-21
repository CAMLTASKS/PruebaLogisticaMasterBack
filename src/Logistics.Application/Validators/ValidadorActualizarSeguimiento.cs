using Logistics.Application.DTOs;
using Logistics.Domain.Enums;
using Logistics.Domain.ValueObjects;

namespace Logistics.Application.Validators;

/// <summary>
/// Validador estricto para actualización de estado logístico y dirección de destino.
/// </summary>
public sealed class ValidadorActualizarSeguimiento : IValidadorEntrada<ActualizarSeguimientoSolicitudDto>
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, string[]> Validar(ActualizarSeguimientoSolicitudDto instancia)
    {
        Dictionary<string, List<string>> errores = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        if (instancia is null)
        {
            errores["solicitud"] = ["El cuerpo de la solicitud es obligatorio."];
            return Convertir(errores);
        }

        if (!Enum.TryParse<EstadoLogisticoEnvio>(instancia.EstadoLogistico?.Trim(), ignoreCase: true, out EstadoLogisticoEnvio estado)
            || !Enum.IsDefined(estado))
        {
            errores["estadoLogistico"] = ["El estado logístico indicado no es válido."];
        }

        if (!string.IsNullOrWhiteSpace(instancia.NuevaDireccionDestino)
            && !Direccion.TryCrear(instancia.NuevaDireccionDestino, out _, out string errorDireccion))
        {
            errores["nuevaDireccionDestino"] = [errorDireccion];
        }

        if (!string.IsNullOrWhiteSpace(instancia.Observacion))
        {
            string obs = instancia.Observacion.Trim();
            if (obs.Length > 250 || obs.Contains('<') || obs.Contains('>'))
            {
                errores["observacion"] = ["La observación no puede superar 250 caracteres ni contener '<' o '>'."];
            }
        }

        return Convertir(errores);
    }

    private static IReadOnlyDictionary<string, string[]> Convertir(Dictionary<string, List<string>> errores)
        => errores.ToDictionary(kv => kv.Key, kv => kv.Value.ToArray(), StringComparer.OrdinalIgnoreCase);
}
