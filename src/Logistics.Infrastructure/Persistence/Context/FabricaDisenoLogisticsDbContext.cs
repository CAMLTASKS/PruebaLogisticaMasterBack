using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Logistics.Infrastructure.Persistence.Context;

/// <summary>
/// Fábrica en tiempo de diseño para generar migraciones de EF Core (<c>dotnet ef migrations</c>)
/// sin acoplar la capa de API ni requerir conexión activa al generar el modelo.
/// </summary>
public sealed class FabricaDisenoLogisticsDbContext : IDesignTimeDbContextFactory<LogisticsDbContext>
{
    /// <inheritdoc />
    public LogisticsDbContext CreateDbContext(string[] args)
    {
        string cadenaConexion = Environment.GetEnvironmentVariable("LOGISTICS_MYSQL_CONNECTION")
            ?? "Server=127.0.0.1;Port=3306;Database=logistics_db;User=logistics_app;Password=ChangeMe_Dev2026!;";

        DbContextOptionsBuilder<LogisticsDbContext> opcionesBuilder = new DbContextOptionsBuilder<LogisticsDbContext>();
        opcionesBuilder.UseMySql(
            cadenaConexion,
            new MySqlServerVersion(new Version(8, 0, 46)));

        return new LogisticsDbContext(opcionesBuilder.Options);
    }
}
