using DotisPardazeshNovin.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotisPardazeshNovin.Infrastructure.Persistence.Configurations;

public class UserAddressConfiguration : IEntityTypeConfiguration<UserAddress>
{
    public void Configure(EntityTypeBuilder<UserAddress> builder)
    {
        builder.ToTable("UserAddresses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.Province)
            .HasMaxLength(200);

        builder.Property(x => x.City)
            .HasMaxLength(200);

        builder.Property(x => x.PostalAddress)
            .HasMaxLength(1000);

        builder.Property(x => x.PostalCode)
            .HasMaxLength(20);

        builder.Property(x => x.ReceiverName)
            .HasMaxLength(200);

        builder.Property(x => x.ReceiverPhoneNumber)
            .HasMaxLength(20);

        builder.HasIndex(x => x.UserId);
    }
}