using System.Globalization;

namespace Logistics.Domain.Exceptions;

/// <summary>
/// Se lanza cuando el valor declarado del paquete supera el tope máximo permitido en BD (por defecto $1.500.000 COP).
/// </summary>
public sealed class LimiteValorDeclaradoExcedidoException : ReglaDominioException
{
    /// <summary>Valor declarado ingresado en pesos colombianos (COP).</summary>
    public decimal ValorDeclaradoActual { get; }

    /// <summary>Tope máximo permitido de valor declarado según configuración vigente.</summary>
    public decimal ValorDeclaradoMaximoPermitido { get; }

    /// <summary>
    /// Inicializa la excepción con el valor declarado y el tope operativo permitido.
    /// </summary>
    public LimiteValorDeclaradoExcedidoException(decimal valorDeclaradoActual, decimal valorDeclaradoMaximoPermitido)
        : base(
            string.Format(
                CultureInfo.InvariantCulture,
                "El valor declarado de {0:N2} COP excede el tope operativo permitido de {1:N2} COP.",
                valorDeclaradoActual,
                valorDeclaradoMaximoPermitido),
            "limite-valor-declarado-excedido")
    {
        ValorDeclaradoActual = valorDeclaradoActual;
        ValorDeclaradoMaximoPermitido = valorDeclaradoMaximoPermitido;
    }
}
