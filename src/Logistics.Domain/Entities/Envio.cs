using Logistics.Domain.Common;
using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Services;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

/// <summary>
/// Entidad raíz de envío / remesa. Conserva un snapshot tarifario inmutable con las tarifas aplicadas al momento de la venta.
/// </summary>
public sealed class Envio : EntidadBase
{
    /// <summary>Consecutivo único de remesa (iniciando en 1000001).</summary>
    public NumeroRemesa NumeroRemesa { get; private set; } = null!;

    /// <summary>Datos completos del remitente (origen y titular de la factura).</summary>
    public ParticipanteEnvio Remitente { get; private set; } = null!;

    /// <summary>Datos completos del destinatario (destino).</summary>
    public ParticipanteEnvio Destinatario { get; private set; } = null!;

    /// <summary>Dimensiones físicas del paquete (L × A × H).</summary>
    public Dimensiones Dimensiones { get; private set; } = null!;

    /// <summary>Volumen calculado del paquete en m³.</summary>
    public Volumen Volumen { get; private set; } = null!;

    /// <summary>Peso registrado del paquete en kg.</summary>
    public Peso Peso { get; private set; } = null!;

    /// <summary>Valor declarado en COP.</summary>
    public Dinero ValorDeclarado { get; private set; } = null!;

    /// <summary>Tarifa base vigente al registrar la venta (snapshot histórico).</summary>
    public decimal TarifaBaseSnapshot { get; private set; }

    /// <summary>Tarifa por kilo adicional vigente al registrar la venta (snapshot histórico).</summary>
    public decimal TarifaKgAdicionalSnapshot { get; private set; }

    /// <summary>Valor bruto del flete liquidado.</summary>
    public decimal ValorBrutoSnapshot { get; private set; }

    /// <summary>Porcentaje de recargo aplicado por valor declarado.</summary>
    public decimal TasaRecargoSnapshot { get; private set; }

    /// <summary>Valor monetario del recargo por valor declarado.</summary>
    public decimal CargoValorDeclaradoSnapshot { get; private set; }

    /// <summary>Subtotal liquidado antes de IVA.</summary>
    public decimal SubtotalSnapshot { get; private set; }

    /// <summary>Tasa de IVA vigente al registrar la venta.</summary>
    public decimal TasaIvaSnapshot { get; private set; }

    /// <summary>Impuesto IVA discriminado.</summary>
    public decimal IvaSnapshot { get; private set; }

    /// <summary>Total a pagar liquidado.</summary>
    public decimal TotalSnapshot { get; private set; }

    /// <summary>Fecha y hora UTC de creación de la remesa.</summary>
    public DateTime FechaCreacion { get; private set; }

    /// <summary>Estado operativo actual de la remesa en la cadena logística.</summary>
    public EstadoLogisticoEnvio EstadoLogistico { get; private set; } = EstadoLogisticoEnvio.Admitido;

    /// <summary>Última observación o novedad de seguimiento registrada.</summary>
    public string? ObservacionSeguimiento { get; private set; }

    /// <summary>Fecha y hora UTC de la última actualización operativa.</summary>
    public DateTime? FechaActualizacionUtc { get; private set; }

    private Envio()
    {
    }

    private Envio(
        Guid id,
        NumeroRemesa numeroRemesa,
        ParticipanteEnvio remitente,
        ParticipanteEnvio destinatario,
        Dimensiones dimensiones,
        Peso peso,
        Dinero valorDeclarado,
        ResultadoLiquidacion liquidacion,
        DateTime fechaCreacion) : base(id)
    {
        NumeroRemesa = numeroRemesa;
        Remitente = remitente;
        Destinatario = destinatario;
        Dimensiones = dimensiones;
        Volumen = liquidacion.Volumen;
        Peso = peso;
        ValorDeclarado = valorDeclarado;

        TarifaBaseSnapshot = liquidacion.TarifaBase;
        TarifaKgAdicionalSnapshot = liquidacion.TarifaKgAdicional;
        ValorBrutoSnapshot = liquidacion.ValorBruto;
        TasaRecargoSnapshot = liquidacion.TasaRecargo;
        CargoValorDeclaradoSnapshot = liquidacion.CargoValorDeclarado;
        SubtotalSnapshot = liquidacion.Subtotal;
        TasaIvaSnapshot = liquidacion.TasaIva;
        IvaSnapshot = liquidacion.ValorIva;
        TotalSnapshot = liquidacion.Total;
        FechaCreacion = fechaCreacion;
        EstadoLogistico = EstadoLogisticoEnvio.Admitido;
    }

    /// <summary>
    /// Actualiza el estado logístico y, opcionalmente, la dirección de destino de la remesa.
    /// </summary>
    /// <exception cref="ReglaDominioException">Si la remesa ya fue entregada.</exception>
    public void ActualizarSeguimiento(
        EstadoLogisticoEnvio nuevoEstado,
        Direccion? nuevaDireccionDestino,
        string? observacion,
        DateTime fechaActualizacionUtc)
    {
        if (EstadoLogistico == EstadoLogisticoEnvio.Entregado)
        {
            throw new ReglaDominioException(
                "No es posible modificar el estado o la dirección de una remesa que ya fue entregada.",
                "envio-ya-entregado");
        }

        EstadoLogistico = nuevoEstado;
        if (nuevaDireccionDestino is not null)
        {
            Destinatario = Destinatario.ActualizarDireccion(nuevaDireccionDestino);
        }

        ObservacionSeguimiento = string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim();
        FechaActualizacionUtc = fechaActualizacionUtc;
    }

    /// <summary>
    /// Crea un nuevo envío recalculando obligatoriamente toda la liquidación en el dominio (principio Zero-Trust).
    /// </summary>
    public static Envio Crear(
        NumeroRemesa numeroRemesa,
        ParticipanteEnvio remitente,
        ParticipanteEnvio destinatario,
        Dimensiones dimensiones,
        Peso peso,
        Dinero valorDeclarado,
        ReglasTarifarias reglas,
        DateTime fechaCreacion)
    {
        ArgumentNullException.ThrowIfNull(numeroRemesa);
        ArgumentNullException.ThrowIfNull(remitente);
        ArgumentNullException.ThrowIfNull(destinatario);

        // Recálculo obligatorio en servidor para garantizar integridad transaccional
        ResultadoLiquidacion liquidacion = CalculadoraTarifasEnvio.Calcular(peso, dimensiones, valorDeclarado, reglas);

        return new Envio(
            Guid.NewGuid(),
            numeroRemesa,
            remitente,
            destinatario,
            dimensiones,
            peso,
            valorDeclarado,
            liquidacion,
            fechaCreacion);
    }
}
