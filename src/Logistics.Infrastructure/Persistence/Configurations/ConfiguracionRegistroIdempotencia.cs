using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración de mapeo EF Core para el control de idempotencia <c>idempotency_records</c>.
/// </summary>
public sealed class ConfiguracionRegistroIdempotencia : IEntityTypeConfiguration<RegistroIdempotencia>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<RegistroIdempotencia> builder)
    {
        builder.ToTable("idempotency_records");
        builder.HasKey(i => i.Clave);

        builder.Property(i => i.Clave).HasColumnName("idempotency_key").HasMaxLength(128).IsRequired();
        builder.Property(i => i.HashSolicitud).HasColumnName("request_hash").HasMaxLength(128).IsRequired();
        builder.Property(i => i.NumeroRemesa).HasColumnName("remesa_number").IsRequired();
        builder.Property(i => i.RespuestaJson).HasColumnName("response_json").HasColumnType("longtext").IsRequired();
        builder.Property(i => i.FechaCreacionUtc).HasColumnName("created_at_utc").IsRequired();
    }
}
