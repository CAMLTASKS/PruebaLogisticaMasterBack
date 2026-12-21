using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración de mapeo EF Core para la bitácora inmutable <c>audit_logs</c>.
/// </summary>
public sealed class ConfiguracionRegistroAuditoria : IEntityTypeConfiguration<RegistroAuditoria>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<RegistroAuditoria> builder)
    {
        builder.ToTable("audit_logs");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.UsuarioId).HasColumnName("user_id").HasMaxLength(100).IsRequired();
        builder.Property(a => a.NombreUsuario).HasColumnName("username").HasMaxLength(100).IsRequired();
        builder.Property(a => a.Entidad).HasColumnName("entity_name").HasMaxLength(80).IsRequired();
        builder.Property(a => a.IdentificadorEntidad).HasColumnName("entity_id").HasMaxLength(120).IsRequired();
        builder.Property(a => a.Accion).HasColumnName("action").HasMaxLength(80).IsRequired();
        builder.Property(a => a.ValorAnterior).HasColumnName("old_value").HasMaxLength(500);
        builder.Property(a => a.ValorNuevo).HasColumnName("new_value").HasMaxLength(500).IsRequired();
        builder.Property(a => a.FechaUtc).HasColumnName("occurred_at_utc").IsRequired();

        builder.HasIndex(a => a.FechaUtc);
    }
}
