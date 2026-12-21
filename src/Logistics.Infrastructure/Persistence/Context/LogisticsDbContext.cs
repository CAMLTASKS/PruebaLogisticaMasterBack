using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Sequences;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Context;

/// <summary>
/// Contexto de Entity Framework Core para MySQL 8.x.
/// Toda consulta se ejecuta mediante LINQ tipado y parametrizado (cero SQL crudo).
/// </summary>
public sealed class LogisticsDbContext : DbContext
{
    /// <summary>Tabla de envíos / remesas con snapshot tarifario inmutable.</summary>
    public DbSet<Envio> Envios => Set<Envio>();

    /// <summary>Tabla de facturas de venta asociadas a cada envío.</summary>
    public DbSet<FacturaVenta> Facturas => Set<FacturaVenta>();

    /// <summary>Tabla de catálogo geográfico DANE (capitales de Colombia).</summary>
    public DbSet<Ciudad> Ciudades => Set<Ciudad>();

    /// <summary>Tabla de usuarios autorizados.</summary>
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    /// <summary>Tabla de parámetros operativos y tarifarios editables en vivo.</summary>
    public DbSet<ParametroTarifario> ParametrosTarifarios => Set<ParametroTarifario>();

    /// <summary>Tabla de rangos de recargo por valor declarado.</summary>
    public DbSet<RangoValorDeclarado> RangosValorDeclarado => Set<RangoValorDeclarado>();

    /// <summary>Tabla contadora atómica para consecutivos de remesa sin huecos.</summary>
    public DbSet<ContadorRemesa> ContadoresRemesa => Set<ContadorRemesa>();

    /// <summary>Bitácora inmutable de auditoría de cambios críticos.</summary>
    public DbSet<RegistroAuditoria> RegistrosAuditoria => Set<RegistroAuditoria>();

    /// <summary>Registro persistente de claves Idempotency-Key.</summary>
    public DbSet<RegistroIdempotencia> RegistrosIdempotencia => Set<RegistroIdempotencia>();

    /// <summary>
    /// Inicializa el contexto con las opciones configuradas por inyección de dependencias.
    /// </summary>
    public LogisticsDbContext(DbContextOptions<LogisticsDbContext> opciones)
        : base(opciones)
    {
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LogisticsDbContext).Assembly);
    }
}
