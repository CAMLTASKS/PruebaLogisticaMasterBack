using Logistics.Domain.Entities;
using Logistics.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración Fluent API para la tabla <c>shipments</c>.
/// Mapea objetos de valor compuestos y el snapshot tarifario inmutable.
/// </summary>
public sealed class EnvioConfiguracion : IEntityTypeConfiguration<Envio>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Envio> builder)
    {
        builder.ToTable("shipments");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(e => e.NumeroRemesa)
            .HasColumnName("remesa_number")
            .HasConversion(
                remesa => remesa.Valor,
                valor => NumeroRemesa.Crear(valor))
            .IsRequired();
        // Segunda barrera contra colisiones de consecutivo
        builder.HasIndex(e => e.NumeroRemesa).IsUnique();

        builder.OwnsOne(e => e.Remitente, remitente => ConfigurarParticipante(remitente, "sender"));
        builder.Navigation(e => e.Remitente).IsRequired();

        builder.OwnsOne(e => e.Destinatario, destinatario => ConfigurarParticipante(destinatario, "recipient"));
        builder.Navigation(e => e.Destinatario).IsRequired();

        builder.OwnsOne(e => e.Dimensiones, dim =>
        {
            dim.Property(d => d.LargoM).HasColumnName("length_m").HasPrecision(8, 4).IsRequired();
            dim.Property(d => d.AnchoM).HasColumnName("width_m").HasPrecision(8, 4).IsRequired();
            dim.Property(d => d.AltoM).HasColumnName("height_m").HasPrecision(8, 4).IsRequired();
            dim.Ignore(d => d.Volumen);
        });
        builder.Navigation(e => e.Dimensiones).IsRequired();

        builder.OwnsOne(e => e.Volumen, vol =>
        {
            vol.Property(v => v.MetrosCubicos).HasColumnName("volume_m3").HasPrecision(10, 6).IsRequired();
        });
        builder.Navigation(e => e.Volumen).IsRequired();

        builder.OwnsOne(e => e.Peso, peso =>
        {
            peso.Property(p => p.Kilogramos).HasColumnName("weight_kg").HasPrecision(8, 2).IsRequired();
        });
        builder.Navigation(e => e.Peso).IsRequired();

        builder.OwnsOne(e => e.ValorDeclarado, val =>
        {
            val.Property(v => v.Monto).HasColumnName("declared_value_cop").HasPrecision(18, 2).IsRequired();
        });
        builder.Navigation(e => e.ValorDeclarado).IsRequired();

        // Snapshot tarifario inmutable
        builder.Property(e => e.TarifaBaseSnapshot).HasColumnName("snapshot_base_fare").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.TarifaKgAdicionalSnapshot).HasColumnName("snapshot_extra_kg_fare").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.ValorBrutoSnapshot).HasColumnName("snapshot_gross_fare").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.TasaRecargoSnapshot).HasColumnName("snapshot_surcharge_rate").HasPrecision(5, 4).IsRequired();
        builder.Property(e => e.CargoValorDeclaradoSnapshot).HasColumnName("snapshot_surcharge_amount").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.SubtotalSnapshot).HasColumnName("snapshot_subtotal").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.TasaIvaSnapshot).HasColumnName("snapshot_iva_rate").HasPrecision(5, 4).IsRequired();
        builder.Property(e => e.IvaSnapshot).HasColumnName("snapshot_iva_amount").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.TotalSnapshot).HasColumnName("snapshot_total").HasPrecision(18, 2).IsRequired();

        builder.Property(e => e.FechaCreacion)
            .HasColumnName("created_at")
            .HasColumnType("datetime(6)")
            .IsRequired();

        builder.Property(e => e.EstadoLogistico)
            .HasColumnName("tracking_status")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(e => e.ObservacionSeguimiento)
            .HasColumnName("tracking_note")
            .HasMaxLength(250);

        builder.Property(e => e.FechaActualizacionUtc)
            .HasColumnName("updated_at")
            .HasColumnType("datetime(6)");
    }

    private static void ConfigurarParticipante(
        OwnedNavigationBuilder<Envio, ParticipanteEnvio> owned,
        string prefijo)
    {
        owned.OwnsOne(p => p.Documento, doc =>
        {
            doc.Property(d => d.Tipo)
                .HasColumnName($"{prefijo}_doc_type")
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();
            doc.Property(d => d.Valor)
                .HasColumnName($"{prefijo}_doc_number")
                .HasMaxLength(20)
                .IsRequired();
        });
        owned.Navigation(p => p.Documento).IsRequired();

        owned.OwnsOne(p => p.Nombre, nom =>
        {
            nom.Property(n => n.PrimerNombre).HasColumnName($"{prefijo}_first_name").HasMaxLength(50).IsRequired();
            nom.Property(n => n.SegundoNombre).HasColumnName($"{prefijo}_second_name").HasMaxLength(50);
            nom.Property(n => n.PrimerApellido).HasColumnName($"{prefijo}_first_surname").HasMaxLength(50).IsRequired();
            nom.Property(n => n.SegundoApellido).HasColumnName($"{prefijo}_second_surname").HasMaxLength(50);
        });
        owned.Navigation(p => p.Nombre).IsRequired();

        owned.Property(p => p.CodigoCiudad)
            .HasColumnName($"{prefijo}_city_code")
            .HasMaxLength(10)
            .IsRequired();

        owned.HasOne<Ciudad>()
            .WithMany()
            .HasForeignKey(p => p.CodigoCiudad)
            .HasPrincipalKey(c => c.Codigo)
            .OnDelete(DeleteBehavior.Restrict);

        owned.OwnsOne(p => p.Direccion, dir =>
        {
            dir.Property(d => d.Valor).HasColumnName($"{prefijo}_address").HasMaxLength(150).IsRequired();
        });
        owned.Navigation(p => p.Direccion).IsRequired();

        owned.OwnsOne(p => p.Telefono, tel =>
        {
            tel.Property(t => t.Valor).HasColumnName($"{prefijo}_phone").HasMaxLength(20).IsRequired();
        });
        owned.Navigation(p => p.Telefono).IsRequired();
    }
}
