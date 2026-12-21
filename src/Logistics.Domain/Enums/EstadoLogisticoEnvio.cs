namespace Logistics.Domain.Enums;

/// <summary>
/// Estados operativos reales del ciclo de vida de una remesa en la red logística.
/// </summary>
public enum EstadoLogisticoEnvio
{
    /// <summary>Remesa registrada y facturada en ventanilla de origen.</summary>
    Admitido = 1,

    /// <summary>Paquete consolidado en bodega de origen para despacho nacional.</summary>
    EnBodegaOrigen = 2,

    /// <summary>Paquete en tránsito terrestre hacia la ciudad de destino.</summary>
    EnTransito = 3,

    /// <summary>Paquete recibido en centro de distribución de destino.</summary>
    EnCentroDistribucion = 4,

    /// <summary>Paquete asignado a vehículo/mensajero para entrega final.</summary>
    EnReparto = 5,

    /// <summary>Novedad operativa reportada (dirección errada, destinatario ausente, etc.).</summary>
    Novedad = 6,

    /// <summary>Entrega confirmada en destino (estado terminal inmutable).</summary>
    Entregado = 7
}
