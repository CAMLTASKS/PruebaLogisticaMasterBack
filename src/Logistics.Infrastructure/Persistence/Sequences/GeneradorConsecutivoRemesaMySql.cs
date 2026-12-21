using Logistics.Application.Ports.Outbound;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Sequences;

/// <summary>
/// Generador atómico de consecutivos de remesa (1000001+) sobre MySQL usando EF Core puro
/// y control de concurrencia optimista dentro de la transacción activa.
/// </summary>
public sealed class GeneradorConsecutivoRemesaMySql : IGeneradorConsecutivoRemesa
{
    private const int MaximoReintentos = 5;
    private readonly LogisticsDbContext _contexto;

    /// <summary>
    /// Inicializa el generador con el contexto transaccional actual.
    /// </summary>
    public GeneradorConsecutivoRemesaMySql(LogisticsDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task<long> ObtenerSiguienteAsync(CancellationToken ct = default)
    {
        for (int intento = 0; intento < MaximoReintentos; intento++)
        {
            ContadorRemesa contador = await _contexto.ContadoresRemesa
                .SingleAsync(c => c.Id == 1, ct);

            contador.UltimoValor += 1;

            try
            {
                await _contexto.SaveChangesAsync(ct);
                return contador.UltimoValor;
            }
            catch (DbUpdateConcurrencyException)
            {
                _contexto.Entry(contador).State = EntityState.Detached;
            }
        }

        throw new InvalidOperationException("No fue posible reservar el consecutivo de remesa tras múltiples reintentos.");
    }
}
