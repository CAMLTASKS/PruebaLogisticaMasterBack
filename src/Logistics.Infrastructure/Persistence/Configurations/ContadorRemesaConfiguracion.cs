using Logistics.Infrastructure.Persistence.Sequences;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración Fluent API para la tabla contadora <c>remesa_counter</c>.
/// </summary>
public sealed class ContadorRemesaConfiguracion : IEntityTypeConfiguration<ContadorRemesa>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ContadorRemesa> builder)
    {
        builder.ToTable("remesa_counter");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        // Token de concurrencia optimista para serializar incrementos concurrentes sin bloqueos manuales
        builder.Property(c => c.UltimoValor)
            .HasColumnName("last_value")
            .IsConcurrencyToken()
            .IsRequired();
    }
}
