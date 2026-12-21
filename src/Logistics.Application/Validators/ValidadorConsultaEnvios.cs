using Logistics.Application.DTOs;
using Logistics.Domain.ValueObjects;

namespace Logistics.Application.Validators;

/// <summary>
/// Validador para consultas de envíos. Compone la validación independiente de paginación y los filtros propios de envío.
/// </summary>
public sealed class ValidadorConsultaEnvios : IValidadorEntrada<ConsultaEnviosDto>
{
    private readonly IValidadorEntrada<ParametrosPaginacionDto> _validadorPaginacion;

    /// <summary>
    /// Inicializa el validador delegando las reglas de paginación a <see cref="ValidadorPaginacion"/>.
    /// </summary>
    public ValidadorConsultaEnvios(IValidadorEntrada<ParametrosPaginacionDto> validadorPaginacion)
    {
        _validadorPaginacion = validadorPaginacion;
    }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string[]> Validar(ConsultaEnviosDto instancia)
    {
        Dictionary<string, string[]> errores = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (instancia is null)
        {
            errores["consulta"] = ["Los parámetros de consulta son obligatorios."];
            return errores;
        }

        foreach (KeyValuePair<string, string[]> kvp in _validadorPaginacion.Validar(instancia.Paginacion))
            errores[kvp.Key] = kvp.Value;

        if (instancia.NumeroRemesa.HasValue && instancia.NumeroRemesa.Value < NumeroRemesa.ValorInicial)
            errores["numeroRemesa"] = [$"El número de remesa debe ser mayor o igual a {NumeroRemesa.ValorInicial}."];

        return errores;
    }
}
