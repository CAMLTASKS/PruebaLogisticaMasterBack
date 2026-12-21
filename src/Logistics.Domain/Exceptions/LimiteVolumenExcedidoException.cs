using System.Globalization;

namespace Logistics.Domain.Exceptions;

/// <summary>
/// Se lanza cuando el volumen calculado del paquete supera el límite operativo máximo configurado en BD (por defecto 1.2 m³).
/// </summary>
public sealed class LimiteVolumenExcedidoException : ReglaDominioException
{
    /// <summary>Volumen calculado del envío en metros cúbicos.</summary>
    public decimal VolumenCalculado { get; }

    /// <summary>Tope máximo volumétrico permitido según configuración vigente.</summary>
    public decimal VolumenMaximoPermitido { get; }

    /// <summary>
    /// Inicializa la excepción con el volumen calculado y el límite máximo permitido.
    /// </summary>
    public LimiteVolumenExcedidoException(decimal volumenCalculado, decimal volumenMaximoPermitido)
        : base(
            string.Format(
                CultureInfo.InvariantCulture,
                "El volumen calculado de {0:0.######} m³ supera el límite máximo permitido de {1:0.######} m³.",
                volumenCalculado,
                volumenMaximoPermitido),
            "limite-volumen-excedido")
    {
        VolumenCalculado = volumenCalculado;
        VolumenMaximoPermitido = volumenMaximoPermitido;
    }
}
