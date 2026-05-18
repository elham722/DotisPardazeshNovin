using DotisPardazeshNovin.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotisPardazeshNovin.Infrastructure.Persistence.Configurations;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SKU)
            .HasMaxLength(200);

        builder.HasIndex(x => x.SKU)
            .IsUnique();

        builder.Property(x => x.Color)
            .HasMaxLength(100);

        builder.Property(x => x.Warranty)
            .HasMaxLength(200);

        builder.Property(x => x.Price)
            .HasPrecision(18, 2);

        builder.Property(x => x.DiscountedPrice)
            .HasPrecision(18, 2);

        builder.Property(x => x.StockQuantity)
            .HasDefaultValue(0);

        builder.Property(x => x.Weight)
            .HasPrecision(10, 3);

        builder.Property(x => x.IsDefault)
            .HasDefaultValue(false);

        // Product relation
        builder.HasOne(x => x.Product)
            .WithMany(x => x.Variants)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Inventory 1-1
        builder.HasOne(x => x.Inventory)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey<Inventory>(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ProductId);
    }
}