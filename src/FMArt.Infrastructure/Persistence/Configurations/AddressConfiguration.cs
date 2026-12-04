using FMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FMart.Infrastructure.Persistence.Configurations;

public sealed class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("addresses");

        builder.HasKey(address => address.Id);

        builder.Property(address => address.Id)
            .ValueGeneratedNever();

        builder.Property(address => address.CustomerProfileId)
            .IsRequired();

        builder.Property(address => address.RecipientName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(address => address.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(address => address.AddressLine1)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(address => address.AddressLine2)
            .HasMaxLength(250)
            .IsRequired(false);

        builder.Property(address => address.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(address => address.State)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(address => address.Country)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(address => address.PostalCode)
            .HasMaxLength(20)
            .IsRequired(false);

        builder.Property(address => address.IsDefault)
            .IsRequired();

        builder.Property(address => address.CreatedAtUtc)
            .IsRequired();

        builder.Property(address => address.UpdatedAtUtc)
            .IsRequired(false);

        builder.HasIndex(address => address.CustomerProfileId);

        // A customer can have only one default address.
        builder.HasIndex(address => address.CustomerProfileId)
            .IsUnique()
            .HasFilter("\"IsDefault\" = TRUE");

        builder.HasOne(address => address.CustomerProfile)
            .WithMany(profile => profile.Addresses)
            .HasForeignKey(address => address.CustomerProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}