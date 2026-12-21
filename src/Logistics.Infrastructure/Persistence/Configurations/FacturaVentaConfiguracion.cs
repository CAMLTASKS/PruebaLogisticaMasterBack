using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración Fluent API para la tabla <c>invoices</c>.
/// </summary>
public sealed class FacturaVentaConfiguracion : IEntityTypeConfiguration<FacturaVenta>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<FacturaVenta> builder)
    {
        builder.ToTable("invoices");

        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(f => f.EnvioId)
            .HasColumnName("shipment_id")
            .HasColumnType("char(36)")
            .IsRequired();
        builder.HasIndex(f => f.EnvioId).IsUnique();

        builder.HasOne<Envio>()
            .WithOne()
            .HasForeignKey<FacturaVenta>(f => f.EnvioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(f => f.NumeroFactura)
            .HasColumnName("invoice_number")
            .HasMaxLength(50)
            .IsRequired();
        builder.HasIndex(f => f.NumeroFactura).IsUnique();

        builder.Property(f => f.TipoDocumentoPagador)
            .HasColumnName("payer_doc_type")
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(f => f.NumeroDocumentoPagador)
            .HasColumnName("payer_doc_number")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(f => f.NombreCompletoPagador)
            .HasColumnName("payer_full_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(f => f.CodigoCiudadPagador)
            .HasColumnName("payer_city_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(f => f.DireccionPagador)
            .HasColumnName("payer_address")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(f => f.TelefonoPagador)
            .HasColumnName("payer_phone")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(f => f.ValorBruto).HasColumnName("gross_amount").HasPrecision(18, 2).IsRequired();
        builder.Property(f => f.CargoValorDeclarado).HasColumnName("surcharge_amount").HasPrecision(18, 2).IsRequired();
        builder.Property(f => f.Subtotal).HasColumnName("subtotal").HasPrecision(18, 2).IsRequired();
        builder.Property(f => f.ValorIva).HasColumnName("iva_amount").HasPrecision(18, 2).IsRequired();
        builder.Property(f => f.ValorTotal).HasColumnName("total_amount").HasPrecision(18, 2).IsRequired();

        builder.Property(f => f.FechaEmision)
            .HasColumnName("issued_at")
            .HasColumnType("datetime(6)")
            .IsRequired();
    }
}
