using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración Fluent API para la tabla <c>pricing_parameters</c>.
/// </summary>
public sealed class ParametroTarifarioConfiguracion : IEntityTypeConfiguration<ParametroTarifario>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ParametroTarifario> builder)
    {
        builder.ToTable("pricing_parameters");

        builder.HasKey(p => p.Clave);
        builder.Property(p => p.Clave)
            .HasColumnName("key")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(p => p.ValorDecimal)
            .HasColumnName("value_decimal")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(p => p.Descripcion)
            .HasColumnName("description")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(p => p.FechaActualizacion)
            .HasColumnName("updated_at")
            .HasColumnType("datetime(6)")
            .IsRequired();
    }
}
