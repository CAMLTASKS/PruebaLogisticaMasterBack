using Logistics.Application.DTOs;

namespace Logistics.Application.Validators;

/// <summary>
/// Validador independiente para parámetros genéricos de paginación.
/// Protege la API contra consultas sin límite que saturen memoria o base de datos.
/// </summary>
public sealed class ValidadorPaginacion : IValidadorEntrada<ParametrosPaginacionDto>
{
    /// <summary>Límite máximo de registros permitidos por página.</summary>
    public const int TamanoMaximoPagina = 100;

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string[]> Validar(ParametrosPaginacionDto instancia)
    {
        Dictionary<string, string[]> errores = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (instancia is null)
        {
            errores["paginacion"] = ["Los parámetros de paginación son obligatorios."];
            return errores;
        }

        if (instancia.Pagina < 1)
            errores["pagina"] = ["El número de página debe ser mayor o igual a 1."];

        if (instancia.TamanoPagina is < 1 or > TamanoMaximoPagina)
            errores["tamanoPagina"] = [$"El tamaño de página debe estar entre 1 y {TamanoMaximoPagina}."];

        return errores;
    }
}
