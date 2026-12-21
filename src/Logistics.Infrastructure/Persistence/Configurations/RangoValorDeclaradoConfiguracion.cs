using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración Fluent API para la tabla <c>declared_value_tiers</c>.
/// </summary>
public sealed class RangoValorDeclaradoConfiguracion : IEntityTypeConfiguration<RangoValorDeclarado>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<RangoValorDeclarado> builder)
    {
        builder.ToTable("declared_value_tiers");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(r => r.MontoMinimoExclusivo)
            .HasColumnName("min_amount_exclusive")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.MontoMaximoInclusivo)
            .HasColumnName("max_amount_inclusive")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.TasaRecargo)
            .HasColumnName("surcharge_rate")
            .HasPrecision(5, 4)
            .IsRequired();

        builder.Property(r => r.Activo)
            .HasColumnName("active")
            .HasDefaultValue(true)
            .IsRequired();
    }
}
