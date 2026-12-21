using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración Fluent API para la tabla <c>cities</c>.
/// </summary>
public sealed class CiudadConfiguracion : IEntityTypeConfiguration<Ciudad>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Ciudad> builder)
    {
        builder.ToTable("cities");

        builder.HasKey(c => c.Codigo);
        builder.Property(c => c.Codigo)
            .HasColumnName("code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(c => c.Nombre)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Departamento)
            .HasColumnName("department")
            .HasMaxLength(100)
            .IsRequired();
    }
}
