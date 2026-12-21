using System.Data.Common;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Logistics.Infrastructure.Persistence.Sequences;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Seeding;

/// <summary>
/// Sembrador de datos idempotente de solo-inserción.
/// Regla de oro: verifica existencia por clave natural y NUNCA ejecuta UPDATE sobre registros existentes,
/// preservando cualquier ajuste tarifario realizado en caliente en la base de datos.
/// </summary>
public static class SembradorDatosLogistica
{
    /// <summary>
    /// Ejecuta la carga inicial idempotente de parámetros, rangos, 32 capitales DANE, usuario inicial y contador de remesa.
    /// </summary>
    public static async Task SembrarAsync(LogisticsDbContext contexto, CancellationToken ct = default)
    {
        if (contexto.Database.IsRelational())
            await contexto.Database.EnsureCreatedAsync(ct);

        await AsegurarColumnasSeguimientoAsync(contexto, ct);
        await AsegurarTablasAuditEIdempotenciaAsync(contexto, ct);

        DateTime ahoraUtc = DateTime.UtcNow;

        await SembrarParametrosAsync(contexto, ahoraUtc, ct);
        await SembrarRangosAsync(contexto, ct);
        await SembrarCiudadesAsync(contexto, ct);
        await SembrarUsuarioInicialAsync(contexto, ct);
        await SembrarContadorRemesaAsync(contexto, ct);

        await contexto.SaveChangesAsync(ct);
    }

    private static async Task AsegurarColumnasSeguimientoAsync(LogisticsDbContext contexto, CancellationToken ct)
    {
        if (!contexto.Database.IsRelational())
            return;

        DbConnection conexion = contexto.Database.GetDbConnection();
        bool cerrarAlFinal = conexion.State != System.Data.ConnectionState.Open;
        if (cerrarAlFinal)
            await conexion.OpenAsync(ct);

        try
        {
            HashSet<string> columnasExistentes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            await using (DbCommand cmd = conexion.CreateCommand())
            {
                cmd.CommandText = """
                    SELECT COLUMN_NAME
                    FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = DATABASE()
                      AND TABLE_NAME = 'shipments'
                      AND COLUMN_NAME IN ('tracking_status', 'tracking_note', 'updated_at');
                    """;
                await using DbDataReader reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    columnasExistentes.Add(reader.GetString(0));
                }
            }

            if (!columnasExistentes.Contains("tracking_status"))
                await contexto.Database.ExecuteSqlRawAsync("ALTER TABLE shipments ADD COLUMN tracking_status VARCHAR(32) NOT NULL DEFAULT 'Admitido';", ct);

            if (!columnasExistentes.Contains("tracking_note"))
                await contexto.Database.ExecuteSqlRawAsync("ALTER TABLE shipments ADD COLUMN tracking_note VARCHAR(250) NULL;", ct);

            if (!columnasExistentes.Contains("updated_at"))
                await contexto.Database.ExecuteSqlRawAsync("ALTER TABLE shipments ADD COLUMN updated_at DATETIME(6) NULL;", ct);
        }
        finally
        {
            if (cerrarAlFinal && conexion.State == System.Data.ConnectionState.Open)
                await conexion.CloseAsync();
        }
    }

    private static async Task AsegurarTablasAuditEIdempotenciaAsync(LogisticsDbContext contexto, CancellationToken ct)
    {
        if (!contexto.Database.IsRelational())
            return;

        await contexto.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS audit_logs (
                id CHAR(36) NOT NULL,
                user_id VARCHAR(100) NOT NULL,
                username VARCHAR(100) NOT NULL,
                entity_name VARCHAR(80) NOT NULL,
                entity_id VARCHAR(120) NOT NULL,
                action VARCHAR(80) NOT NULL,
                old_value VARCHAR(500) NULL,
                new_value VARCHAR(500) NOT NULL,
                occurred_at_utc DATETIME(6) NOT NULL,
                PRIMARY KEY (id),
                INDEX IX_audit_logs_occurred_at_utc (occurred_at_utc)
            );
            """, ct);

        await contexto.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS idempotency_records (
                idempotency_key VARCHAR(128) NOT NULL,
                request_hash VARCHAR(128) NOT NULL,
                remesa_number BIGINT NOT NULL,
                response_json LONGTEXT NOT NULL,
                created_at_utc DATETIME(6) NOT NULL,
                PRIMARY KEY (idempotency_key)
            );
            """, ct);
    }

    private static async Task SembrarParametrosAsync(
        LogisticsDbContext contexto,
        DateTime ahoraUtc,
        CancellationToken ct)
    {
        (string Clave, decimal Valor, string Descripcion)[] requeridos =
        [
            ("BASE_WEIGHT_KG", 5.0m, "Peso base incluido en tarifa general (kg)"),
            ("BASE_FARE_COP", 45000.0m, "Tarifa plana para peso base (COP)"),
            ("EXTRA_KG_FARE_COP", 2000.0m, "Tarifa por cada kilogramo adicional (COP)"),
            ("MAX_DECLARED_VALUE_COP", 1500000.0m, "Límite superior legal para valor declarado (COP)"),
            ("MAX_VOLUME_M3", 1.2m, "Capacidad volumétrica máxima de admisión (m3)"),
            ("IVA_RATE", 0.19m, "Tasa impositiva del valor agregado")
        ];

        List<string> clavesExistentesLista = await contexto.ParametrosTarifarios
            .AsNoTracking()
            .Select(p => p.Clave)
            .ToListAsync(ct);
        HashSet<string> clavesExistentes = new HashSet<string>(clavesExistentesLista, StringComparer.OrdinalIgnoreCase);

        foreach ((string clave, decimal valor, string descripcion) in requeridos)
        {
            if (!clavesExistentes.Contains(clave))
                await contexto.ParametrosTarifarios.AddAsync(new ParametroTarifario(clave, valor, descripcion, ahoraUtc), ct);
        }
    }

    private static async Task SembrarRangosAsync(LogisticsDbContext contexto, CancellationToken ct)
    {
        (decimal Min, decimal Max, decimal Tasa)[] rangosPorDefecto =
        [
            (0m, 100_000m, 0.010m),
            (100_000m, 500_000m, 0.015m),
            (500_000m, 750_000m, 0.025m),
            (750_000m, 1_000_000m, 0.030m),
            (1_000_000m, 1_500_000m, 0.040m)
        ];

        List<(decimal Min, decimal Max)> existentesLista = await contexto.RangosValorDeclarado
            .AsNoTracking()
            .Select(r => new ValueTuple<decimal, decimal>(r.MontoMinimoExclusivo, r.MontoMaximoInclusivo))
            .ToListAsync(ct);

        HashSet<(decimal, decimal)> existentes = existentesLista.ToHashSet();

        foreach ((decimal min, decimal max, decimal tasa) in rangosPorDefecto)
        {
            if (!existentes.Contains((min, max)))
                await contexto.RangosValorDeclarado.AddAsync(new RangoValorDeclarado(min, max, tasa, activo: true), ct);
        }
    }

    private static async Task SembrarCiudadesAsync(LogisticsDbContext contexto, CancellationToken ct)
    {
        (string Codigo, string Nombre, string Departamento)[] capitales =
        [
            ("91001", "Leticia", "Amazonas"),
            ("05001", "Medellín", "Antioquia"),
            ("81001", "Arauca", "Arauca"),
            ("08001", "Barranquilla", "Atlántico"),
            ("11001", "Bogotá, D.C.", "Bogotá / Cundinamarca"),
            ("13001", "Cartagena de Indias", "Bolívar"),
            ("15001", "Tunja", "Boyacá"),
            ("17001", "Manizales", "Caldas"),
            ("18001", "Florencia", "Caquetá"),
            ("85001", "Yopal", "Casanare"),
            ("19001", "Popayán", "Cauca"),
            ("20001", "Valledupar", "Cesar"),
            ("27001", "Quibdó", "Chocó"),
            ("23001", "Montería", "Córdoba"),
            ("94001", "Inírida", "Guainía"),
            ("95001", "San José del Guaviare", "Guaviare"),
            ("41001", "Neiva", "Huila"),
            ("44001", "Riohacha", "La Guajira"),
            ("47001", "Santa Marta", "Magdalena"),
            ("50001", "Villavicencio", "Meta"),
            ("52001", "Pasto", "Nariño"),
            ("54001", "Cúcuta", "Norte de Santander"),
            ("86001", "Mocoa", "Putumayo"),
            ("63001", "Armenia", "Quindío"),
            ("66001", "Pereira", "Risaralda"),
            ("88001", "San Andrés", "San Andrés y Providencia"),
            ("68001", "Bucaramanga", "Santander"),
            ("70001", "Sincelejo", "Sucre"),
            ("73001", "Ibagué", "Tolima"),
            ("76001", "Cali", "Valle del Cauca"),
            ("97001", "Mitú", "Vaupés"),
            ("99001", "Puerto Carreño", "Vichada")
        ];

        List<string> codigosExistentesLista = await contexto.Ciudades
            .AsNoTracking()
            .Select(c => c.Codigo)
            .ToListAsync(ct);
        HashSet<string> codigosExistentes = new HashSet<string>(codigosExistentesLista, StringComparer.OrdinalIgnoreCase);

        foreach ((string codigo, string nombre, string departamento) in capitales)
        {
            if (!codigosExistentes.Contains(codigo))
                await contexto.Ciudades.AddAsync(new Ciudad(codigo, nombre, departamento), ct);
        }
    }

    private static async Task SembrarUsuarioInicialAsync(LogisticsDbContext contexto, CancellationToken ct)
    {
        (string NombreUsuario, string Correo, string Contrasena, string NombreCompleto, string Rol)[] usuariosPorDefecto =
        [
            (
                "admin.logistica",
                "operaciones@interrapidisimo.com",
                "Admision2026*",
                "Coordinador de Admisión Logística",
                "CoordinadorLogistico"
            ),
            (
                "coordinador.logistica",
                "coordinador@interrapidisimo.com",
                "Admision2026*",
                "Coordinador Logístico Nacional",
                "CoordinadorLogistico"
            ),
            (
                "operador.logistica",
                "operador@interrapidisimo.com",
                "Operador2026*",
                "Operador Logístico de Ventanilla",
                "OperadorLogistico"
            )
        ];

        List<string> existentesLista = await contexto.Usuarios
            .AsNoTracking()
            .Select(u => u.NombreUsuario)
            .ToListAsync(ct);
        HashSet<string> existentes = new HashSet<string>(existentesLista, StringComparer.OrdinalIgnoreCase);

        foreach ((string nombreUsuario, string correo, string contrasena, string nombreCompleto, string rol) in usuariosPorDefecto)
        {
            if (existentes.Contains(nombreUsuario))
                continue;

            string hash = BCrypt.Net.BCrypt.HashPassword(contrasena, workFactor: 12);
            Usuario usuario = new Usuario(
                Guid.NewGuid(),
                nombreUsuario,
                correo,
                hash,
                nombreCompleto,
                rol,
                activo: true);

            await contexto.Usuarios.AddAsync(usuario, ct);
        }
    }

    private static async Task SembrarContadorRemesaAsync(LogisticsDbContext contexto, CancellationToken ct)
    {
        bool existe = await contexto.ContadoresRemesa.AnyAsync(c => c.Id == 1, ct);
        if (existe)
            return;

        // Sembrado en 1000000 para que el primer envío asignado obtenga estrictamente 1000001
        await contexto.ContadoresRemesa.AddAsync(new ContadorRemesa
        {
            Id = 1,
            UltimoValor = 1_000_000
        }, ct);
    }
}
