using DotisPardazeshNovin.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotisPardazeshNovin.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Gateway)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.RefNumber)
            .HasMaxLength(300);

        builder.Property(x => x.TrackingCode)
            .HasMaxLength(300);

        builder.HasIndex(x => x.RefNumber)
            .IsUnique();

        builder.HasIndex(x => x.TrackingCode);

        builder.Property(x => x.IsSuccess)
            .HasDefaultValue(false);

        builder.HasOne(x => x.Order)
            .WithOne(x => x.Payment)
            .HasForeignKey<Payment>(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}