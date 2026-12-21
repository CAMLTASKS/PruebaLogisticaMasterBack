using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Logistics.Application.DTOs;
using Logistics.Application.Exceptions;
using Logistics.Application.Ports.Inbound;
using Logistics.Application.Ports.Outbound;
using Logistics.Application.Validators;
using Logistics.Domain.Entities;
using Logistics.Domain.Services;
using Logistics.Domain.ValueObjects;

namespace Logistics.Application.UseCases.Comandos.CrearEnvio;

/// <summary>
/// Caso de uso de escritura (Comando) para admisión, liquidación tarifaria en servidor y facturación al remitente.
/// Aplica principio Zero-Trust recalculando todos los valores en el dominio con parámetros vivos de BD.
/// </summary>
public sealed class CasoUsoCrearEnvio : ICasoUsoCrearEnvio
{
    private readonly IValidadorEntrada<CrearEnvioSolicitudDto> _validador;
    private readonly IRepositorioCiudades _repositorioCiudades;
    private readonly IRepositorioConfiguracionTarifaria _repositorioTarifas;
    private readonly IRepositorioEnvios _repositorioEnvios;
    private readonly IRepositorioFacturas _repositorioFacturas;
    private readonly IRepositorioIdempotencia _repositorioIdempotencia;
    private readonly INotificadorTracking _notificadorTracking;
    private readonly IGeneradorConsecutivoRemesa _generadorRemesa;
    private readonly IUnidadTrabajo _unidadTrabajo;
    private readonly IRelojSistema _reloj;

    /// <summary>
    /// Inicializa el comando con sus puertos de salida y validador de entrada.
    /// </summary>
    public CasoUsoCrearEnvio(
        IValidadorEntrada<CrearEnvioSolicitudDto> validador,
        IRepositorioCiudades repositorioCiudades,
        IRepositorioConfiguracionTarifaria repositorioTarifas,
        IRepositorioEnvios repositorioEnvios,
        IRepositorioFacturas repositorioFacturas,
        IRepositorioIdempotencia repositorioIdempotencia,
        INotificadorTracking notificadorTracking,
        IGeneradorConsecutivoRemesa generadorRemesa,
        IUnidadTrabajo unidadTrabajo,
        IRelojSistema reloj)
    {
        _validador = validador;
        _repositorioCiudades = repositorioCiudades;
        _repositorioTarifas = repositorioTarifas;
        _repositorioEnvios = repositorioEnvios;
        _repositorioFacturas = repositorioFacturas;
        _repositorioIdempotencia = repositorioIdempotencia;
        _notificadorTracking = notificadorTracking;
        _generadorRemesa = generadorRemesa;
        _unidadTrabajo = unidadTrabajo;
        _reloj = reloj;
    }

    /// <inheritdoc />
    public async Task<EnvioRegistradoDto> EjecutarAsync(
        CrearEnvioSolicitudDto solicitud,
        string? claveIdempotencia = null,
        CancellationToken ct = default)
    {
        // 1. Validación estricta de formato y obligatoriedad en servidor
        _validador.ValidarOArrojar(solicitud);

        // 1.1 Verificación de Idempotency-Key para evitar duplicación ante doble clic o reintentos
        string? claveLimpia = string.IsNullOrWhiteSpace(claveIdempotencia) ? null : claveIdempotencia.Trim();
        string? hashSolicitud = null;
        if (claveLimpia is not null)
        {
            hashSolicitud = CalcularHashSolicitud(solicitud);
            RegistroIdempotencia? existente = await _repositorioIdempotencia.ObtenerPorClaveAsync(claveLimpia, ct);
            if (existente is not null)
            {
                if (!existente.HashSolicitud.Equals(hashSolicitud, StringComparison.Ordinal))
                {
                    throw new ConflictoIdempotenciaException(
                        "La clave Idempotency-Key ya fue utilizada con un envío distinto.");
                }

                EnvioRegistradoDto? respuestaPrevia = JsonSerializer.Deserialize<EnvioRegistradoDto>(existente.RespuestaJson);
                if (respuestaPrevia is not null)
                    return respuestaPrevia;
            }
        }

        // 2. Verificación referencial de ciudades DANE en una sola consulta por lote (evita doble round-trip a BD)
        string codigoOrigen = solicitud.Remitente.CodigoCiudad.Trim();
        string codigoDestino = solicitud.Destinatario.CodigoCiudad.Trim();
        string[] codigosConsultar = codigoOrigen.Equals(codigoDestino, StringComparison.OrdinalIgnoreCase)
            ? [codigoOrigen]
            : [codigoOrigen, codigoDestino];

        IReadOnlyDictionary<string, Ciudad> ciudades = await _repositorioCiudades.ObtenerPorCodigosAsync(codigosConsultar, ct);
        ciudades.TryGetValue(codigoOrigen, out Ciudad? ciudadOrigen);
        ciudades.TryGetValue(codigoDestino, out Ciudad? ciudadDestino);

        Dictionary<string, string[]> erroresCiudad = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        if (ciudadOrigen is null)
            erroresCiudad["remitente.codigoCiudad"] = ["La ciudad de origen seleccionada no existe en el catálogo DANE."];
        if (ciudadDestino is null)
            erroresCiudad["destinatario.codigoCiudad"] = ["La ciudad de destino seleccionada no existe en el catálogo DANE."];

        if (erroresCiudad.Count > 0)
            throw new ValidacionEntradaException(erroresCiudad);

        // 3. Construcción de objetos de valor de dominio
        ParticipanteEnvio remitente = ConstruirParticipante(solicitud.Remitente);
        ParticipanteEnvio destinatario = ConstruirParticipante(solicitud.Destinatario);
        Dimensiones dimensiones = Dimensiones.Crear(solicitud.LargoM, solicitud.AnchoM, solicitud.AltoM);
        Peso peso = Peso.DesdeKilogramos(solicitud.PesoKg);
        Dinero valorDeclarado = Dinero.Positivo(solicitud.ValorDeclaradoCop);

        // 4. Lectura viva de reglas tarifarias desde BD y pre-validación de límites antes de abrir transacción
        ReglasTarifarias reglas = await _repositorioTarifas.ObtenerReglasVigentesAsync(ct);
        _ = CalculadoraTarifasEnvio.Calcular(peso, dimensiones, valorDeclarado, reglas);

        // 5. Transacción atómica: reserva de consecutivo sin huecos + envío + factura al remitente
        await _unidadTrabajo.IniciarTransaccionAsync(ct);
        try
        {
            long consecutivo = await _generadorRemesa.ObtenerSiguienteAsync(ct);
            NumeroRemesa numeroRemesa = NumeroRemesa.Crear(consecutivo);
            DateTime ahoraUtc = _reloj.UtcAhora;

            Envio envio = Envio.Crear(
                numeroRemesa,
                remitente,
                destinatario,
                dimensiones,
                peso,
                valorDeclarado,
                reglas,
                ahoraUtc);

            string numeroFactura = $"FAC-{numeroRemesa.Valor}";
            FacturaVenta factura = FacturaVenta.EmitirParaRemitente(envio, numeroFactura, ahoraUtc);

            await _repositorioEnvios.AgregarAsync(envio, ct);
            await _repositorioFacturas.AgregarAsync(factura, ct);

            EnvioRegistradoDto resultado = MapearResultado(envio, factura, ciudadOrigen!.Nombre, ciudadDestino!.Nombre);

            if (claveLimpia is not null && hashSolicitud is not null)
            {
                RegistroIdempotencia registroIdempotencia = RegistroIdempotencia.Crear(
                    claveLimpia,
                    hashSolicitud,
                    numeroRemesa.Valor,
                    JsonSerializer.Serialize(resultado),
                    ahoraUtc);
                await _repositorioIdempotencia.AgregarAsync(registroIdempotencia, ct);
            }

            await _unidadTrabajo.GuardarCambiosAsync(ct);
            await _unidadTrabajo.ConfirmarTransaccionAsync(ct);

            await _notificadorTracking.NotificarEnvioCreadoAsync(resultado, ct);
            return resultado;
        }
        catch
        {
            await _unidadTrabajo.RevertirTransaccionAsync(ct);
            throw;
        }
    }

    private static string CalcularHashSolicitud(CrearEnvioSolicitudDto solicitud)
    {
        string json = JsonSerializer.Serialize(solicitud);
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        return Convert.ToHexString(bytes);
    }

    private static ParticipanteEnvio ConstruirParticipante(CrearParticipanteDto dto)
    {
        TipoDocumento tipoDoc = Enum.Parse<TipoDocumento>(dto.TipoDocumento.Trim(), ignoreCase: true);
        return ParticipanteEnvio.Crear(
            NumeroDocumento.Crear(tipoDoc, dto.NumeroDocumento),
            NombrePersona.Crear(dto.PrimerNombre, dto.SegundoNombre, dto.PrimerApellido, dto.SegundoApellido),
            dto.CodigoCiudad,
            Direccion.Crear(dto.Direccion),
            Telefono.Crear(dto.Telefono));
    }

    private static EnvioRegistradoDto MapearResultado(
        Envio envio,
        FacturaVenta factura,
        string nombreCiudadOrigen,
        string nombreCiudadDestino)
    {
        DetalleParticipanteDto remitenteDto = MapearParticipante(envio.Remitente, nombreCiudadOrigen);
        DetalleParticipanteDto destinatarioDto = MapearParticipante(envio.Destinatario, nombreCiudadDestino);

        LiquidacionDto liquidacionDto = new LiquidacionDto(
            envio.TarifaBaseSnapshot,
            envio.TarifaKgAdicionalSnapshot,
            envio.ValorBrutoSnapshot,
            envio.TasaRecargoSnapshot,
            envio.CargoValorDeclaradoSnapshot,
            envio.SubtotalSnapshot,
            envio.TasaIvaSnapshot,
            envio.IvaSnapshot,
            envio.TotalSnapshot);

        FacturaVentaDto facturaDto = new FacturaVentaDto(
            factura.NumeroFactura,
            factura.TipoDocumentoPagador.ToString(),
            factura.NumeroDocumentoPagador,
            factura.NombreCompletoPagador,
            factura.CodigoCiudadPagador,
            nombreCiudadOrigen,
            factura.DireccionPagador,
            factura.TelefonoPagador,
            factura.ValorBruto,
            factura.CargoValorDeclarado,
            factura.Subtotal,
            factura.ValorIva,
            factura.ValorTotal,
            factura.FechaEmision);

        return new EnvioRegistradoDto(
            envio.Id,
            envio.NumeroRemesa.Valor,
            remitenteDto,
            destinatarioDto,
            envio.Dimensiones.LargoM,
            envio.Dimensiones.AnchoM,
            envio.Dimensiones.AltoM,
            envio.Volumen.MetrosCubicos,
            envio.Peso.Kilogramos,
            envio.ValorDeclarado.Monto,
            liquidacionDto,
            facturaDto,
            envio.FechaCreacion);
    }

    private static DetalleParticipanteDto MapearParticipante(ParticipanteEnvio participante, string nombreCiudad) => new(
        participante.Documento.Tipo.ToString(),
        participante.Documento.Valor,
        participante.Nombre.PrimerNombre,
        participante.Nombre.SegundoNombre,
        participante.Nombre.PrimerApellido,
        participante.Nombre.SegundoApellido,
        participante.Nombre.NombreCompleto,
        participante.CodigoCiudad,
        nombreCiudad,
        participante.Direccion.Valor,
        participante.Telefono.Valor);
}
