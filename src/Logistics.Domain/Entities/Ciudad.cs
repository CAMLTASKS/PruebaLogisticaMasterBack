using Logistics.Domain.Exceptions;

namespace Logistics.Domain.Entities;

/// <summary>
/// Entidad de catálogo geográfico DANE (capitales departamentales de Colombia).
/// </summary>
public sealed class Ciudad
{
    /// <summary>Código DANE del municipio (clave natural, 5 dígitos).</summary>
    public string Codigo { get; private set; } = string.Empty;

    /// <summary>Nombre oficial de la ciudad.</summary>
    public string Nombre { get; private set; } = string.Empty;

    /// <summary>Departamento al que pertenece la ciudad.</summary>
    public string Departamento { get; private set; } = string.Empty;

    private Ciudad()
    {
    }

    /// <summary>
    /// Crea una ciudad del catálogo DANE validando sus atributos obligatorios.
    /// </summary>
    public Ciudad(string codigo, string nombre, string departamento)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ReglaDominioException("El código DANE de la ciudad es obligatorio.", "ciudad-invalida");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ReglaDominioException("El nombre de la ciudad es obligatorio.", "ciudad-invalida");
        if (string.IsNullOrWhiteSpace(departamento))
            throw new ReglaDominioException("El departamento de la ciudad es obligatorio.", "ciudad-invalida");

        Codigo = codigo.Trim();
        Nombre = nombre.Trim();
        Departamento = departamento.Trim();
    }
}
