using Logistics.Domain.Common;
using Logistics.Domain.Exceptions;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

/// <summary>
/// Entidad de factura de venta generada para el envío.
/// Por regla de negocio, la factura se emite SIEMPRE a nombre y datos completos del remitente.
/// </summary>
public sealed class FacturaVenta : EntidadBase
{
    /// <summary>Identificador del envío asociado.</summary>
    public Guid EnvioId { get; private set; }

    /// <summary>Número único del comprobante de factura.</summary>
    public string NumeroFactura { get; private set; } = string.Empty;

    /// <summary>Tipo de documento del titular pagador (remitente).</summary>
    public TipoDocumento TipoDocumentoPagador { get; private set; }

    /// <summary>Número de documento del titular pagador (remitente).</summary>
    public string NumeroDocumentoPagador { get; private set; } = string.Empty;

    /// <summary>Nombre completo del titular pagador (remitente).</summary>
    public string NombreCompletoPagador { get; private set; } = string.Empty;

    /// <summary>Código DANE de la ciudad del remitente.</summary>
    public string CodigoCiudadPagador { get; private set; } = string.Empty;

    /// <summary>Dirección del remitente.</summary>
    public string DireccionPagador { get; private set; } = string.Empty;

    /// <summary>Teléfono del remitente.</summary>
    public string TelefonoPagador { get; private set; } = string.Empty;

    /// <summary>Valor bruto del flete facturado (COP).</summary>
    public decimal ValorBruto { get; private set; }

    /// <summary>Cargo por valor declarado facturado (COP).</summary>
    public decimal CargoValorDeclarado { get; private set; }

    /// <summary>Subtotal facturado antes de IVA (COP).</summary>
    public decimal Subtotal { get; private set; }

    /// <summary>Impuesto IVA discriminado (COP).</summary>
    public decimal ValorIva { get; private set; }

    /// <summary>Valor total de la factura (COP).</summary>
    public decimal ValorTotal { get; private set; }

    /// <summary>Fecha y hora UTC de emisión de la factura.</summary>
    public DateTime FechaEmision { get; private set; }

    private FacturaVenta()
    {
    }

    private FacturaVenta(
        Guid id,
        Guid envioId,
        string numeroFactura,
        ParticipanteEnvio remitente,
        decimal valorBruto,
        decimal cargoValorDeclarado,
        decimal subtotal,
        decimal valorIva,
        decimal valorTotal,
        DateTime fechaEmision) : base(id)
    {
        EnvioId = envioId;
        NumeroFactura = numeroFactura;
        TipoDocumentoPagador = remitente.Documento.Tipo;
        NumeroDocumentoPagador = remitente.Documento.Valor;
        NombreCompletoPagador = remitente.Nombre.NombreCompleto;
        CodigoCiudadPagador = remitente.CodigoCiudad;
        DireccionPagador = remitente.Direccion.Valor;
        TelefonoPagador = remitente.Telefono.Valor;
        ValorBruto = valorBruto;
        CargoValorDeclarado = cargoValorDeclarado;
        Subtotal = subtotal;
        ValorIva = valorIva;
        ValorTotal = valorTotal;
        FechaEmision = fechaEmision;
    }

    /// <summary>
    /// Emite la factura de venta copiando de forma inmutable los datos completos del remitente y los totales liquidados.
    /// </summary>
    public static FacturaVenta EmitirParaRemitente(Envio envio, string numeroFactura, DateTime fechaEmision)
    {
        ArgumentNullException.ThrowIfNull(envio);

        if (string.IsNullOrWhiteSpace(numeroFactura))
            throw new ReglaDominioException("El número de factura es obligatorio.", "numero-factura-invalido");

        // Regla obligatoria: la factura siempre pertenece al remitente
        return new FacturaVenta(
            Guid.NewGuid(),
            envio.Id,
            numeroFactura.Trim(),
            envio.Remitente,
            envio.ValorBrutoSnapshot,
            envio.CargoValorDeclaradoSnapshot,
            envio.SubtotalSnapshot,
            envio.IvaSnapshot,
            envio.TotalSnapshot,
            fechaEmision);
    }
}
