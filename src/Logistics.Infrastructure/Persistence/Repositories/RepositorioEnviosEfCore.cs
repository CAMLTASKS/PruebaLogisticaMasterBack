using Logistics.Application.DTOs;
using Logistics.Application.Ports.Outbound;
using Logistics.Domain.Entities;
using Logistics.Domain.ValueObjects;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

/// <summary>
/// Adaptador de salida EF Core para persistencia y consultas optimizadas (<c>AsNoTracking</c>) de envíos.
/// </summary>
public sealed class RepositorioEnviosEfCore : IRepositorioEnvios
{
    private readonly LogisticsDbContext _contexto;

    /// <summary>
    /// Inicializa el repositorio con el contexto de base de datos.
    /// </summary>
    public RepositorioEnviosEfCore(LogisticsDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task AgregarAsync(Envio envio, CancellationToken ct = default)
        => await _contexto.Envios.AddAsync(envio, ct);

    /// <inheritdoc />
    public async Task<EnvioRegistradoDto?> ObtenerDetallePorRemesaAsync(long numeroRemesa, CancellationToken ct = default)
    {
        NumeroRemesa remesaBuscada = NumeroRemesa.Crear(numeroRemesa);

        // Proyección directa en una sola consulta SQL con JOINs (sin N+1 y sin tracking)
        EnvioRegistradoDto? resultado = await (
            from envio in _contexto.Envios.AsNoTracking()
            join factura in _contexto.Facturas.AsNoTracking() on envio.Id equals factura.EnvioId
            join ciudadOrigen in _contexto.Ciudades.AsNoTracking() on envio.Remitente.CodigoCiudad equals ciudadOrigen.Codigo
            join ciudadDestino in _contexto.Ciudades.AsNoTracking() on envio.Destinatario.CodigoCiudad equals ciudadDestino.Codigo
            where envio.NumeroRemesa == remesaBuscada
            select new EnvioRegistradoDto(
                envio.Id,
                envio.NumeroRemesa.Valor,
                new DetalleParticipanteDto(
                    envio.Remitente.Documento.Tipo.ToString(),
                    envio.Remitente.Documento.Valor,
                    envio.Remitente.Nombre.PrimerNombre,
                    envio.Remitente.Nombre.SegundoNombre,
                    envio.Remitente.Nombre.PrimerApellido,
                    envio.Remitente.Nombre.SegundoApellido,
                    envio.Remitente.Nombre.NombreCompleto,
                    envio.Remitente.CodigoCiudad,
                    ciudadOrigen.Nombre,
                    envio.Remitente.Direccion.Valor,
                    envio.Remitente.Telefono.Valor),
                new DetalleParticipanteDto(
                    envio.Destinatario.Documento.Tipo.ToString(),
                    envio.Destinatario.Documento.Valor,
                    envio.Destinatario.Nombre.PrimerNombre,
                    envio.Destinatario.Nombre.SegundoNombre,
                    envio.Destinatario.Nombre.PrimerApellido,
                    envio.Destinatario.Nombre.SegundoApellido,
                    envio.Destinatario.Nombre.NombreCompleto,
                    envio.Destinatario.CodigoCiudad,
                    ciudadDestino.Nombre,
                    envio.Destinatario.Direccion.Valor,
                    envio.Destinatario.Telefono.Valor),
                envio.Dimensiones.LargoM,
                envio.Dimensiones.AnchoM,
                envio.Dimensiones.AltoM,
                envio.Volumen.MetrosCubicos,
                envio.Peso.Kilogramos,
                envio.ValorDeclarado.Monto,
                new LiquidacionDto(
                    envio.TarifaBaseSnapshot,
                    envio.TarifaKgAdicionalSnapshot,
                    envio.ValorBrutoSnapshot,
                    envio.TasaRecargoSnapshot,
                    envio.CargoValorDeclaradoSnapshot,
                    envio.SubtotalSnapshot,
                    envio.TasaIvaSnapshot,
                    envio.IvaSnapshot,
                    envio.TotalSnapshot),
                new FacturaVentaDto(
                    factura.NumeroFactura,
                    factura.TipoDocumentoPagador.ToString(),
                    factura.NumeroDocumentoPagador,
                    factura.NombreCompletoPagador,
                    factura.CodigoCiudadPagador,
                    ciudadOrigen.Nombre,
                    factura.DireccionPagador,
                    factura.TelefonoPagador,
                    factura.ValorBruto,
                    factura.CargoValorDeclarado,
                    factura.Subtotal,
                    factura.ValorIva,
                    factura.ValorTotal,
                    factura.FechaEmision),
                envio.FechaCreacion,
                envio.EstadoLogistico.ToString(),
                envio.ObservacionSeguimiento)
        ).FirstOrDefaultAsync(ct);

        return resultado;
    }

    /// <inheritdoc />
    public async Task<Envio?> ObtenerPorRemesaParaActualizarAsync(long numeroRemesa, CancellationToken ct = default)
    {
        NumeroRemesa remesaBuscada = NumeroRemesa.Crear(numeroRemesa);
        return await _contexto.Envios.FirstOrDefaultAsync(e => e.NumeroRemesa == remesaBuscada, ct);
    }

    /// <inheritdoc />
    public async Task<ResultadoPaginadoDto<ResumenEnvioDto>> ListarAsync(
        int pagina,
        int tamanoPagina,
        long? numeroRemesa,
        CancellationToken ct = default)
    {
        IQueryable<Envio> consultaBase = _contexto.Envios.AsNoTracking();

        if (numeroRemesa.HasValue)
        {
            NumeroRemesa filtroRemesa = NumeroRemesa.Crear(numeroRemesa.Value);
            consultaBase = consultaBase.Where(e => e.NumeroRemesa == filtroRemesa);
        }

        int totalRegistros = await consultaBase.CountAsync(ct);

        List<ResumenEnvioDto> elementos = await (
            from envio in consultaBase
            join ciudadOrigen in _contexto.Ciudades.AsNoTracking() on envio.Remitente.CodigoCiudad equals ciudadOrigen.Codigo
            join ciudadDestino in _contexto.Ciudades.AsNoTracking() on envio.Destinatario.CodigoCiudad equals ciudadDestino.Codigo
            orderby envio.FechaCreacion descending
            select new ResumenEnvioDto(
                envio.NumeroRemesa.Valor,
                ciudadOrigen.Nombre,
                envio.Remitente.Direccion.Valor,
                ciudadDestino.Nombre,
                envio.Destinatario.Direccion.Valor,
                envio.Peso.Kilogramos,
                envio.Volumen.MetrosCubicos,
                envio.ValorDeclarado.Monto,
                envio.TotalSnapshot,
                envio.FechaCreacion,
                envio.EstadoLogistico.ToString())
        )
        .Skip((pagina - 1) * tamanoPagina)
        .Take(tamanoPagina)
        .ToListAsync(ct);

        return new ResultadoPaginadoDto<ResumenEnvioDto>(elementos, pagina, tamanoPagina, totalRegistros);
    }
}
