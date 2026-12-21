using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración Fluent API para la tabla <c>users</c>.
/// </summary>
public sealed class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(u => u.NombreUsuario)
            .HasColumnName("username")
            .HasMaxLength(50)
            .IsRequired();
        builder.HasIndex(u => u.NombreUsuario).IsUnique();

        builder.Property(u => u.Correo)
            .HasColumnName("email")
            .HasMaxLength(100)
            .IsRequired();
        builder.HasIndex(u => u.Correo).IsUnique();

        builder.Property(u => u.ClaveHash)
            .HasColumnName("password_hash")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(u => u.NombreCompleto)
            .HasColumnName("full_name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(u => u.Rol)
            .HasColumnName("role")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(u => u.Activo)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();
    }
}
