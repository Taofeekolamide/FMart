using FMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FMart.Infrastructure.Persistence.Configurations;

public sealed class ProductImageConfiguration
    : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("product_images");

        builder.HasKey(image => image.Id);

        builder.Property(image => image.Id)
            .ValueGeneratedNever();

        builder.Property(image => image.ProductId)
            .IsRequired();

        builder.Property(image => image.ImageUrl)
            .IsRequired()
            .HasMaxLength(2048);

        builder.Property(image => image.StorageKey)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(image => image.AltText)
            .HasMaxLength(250)
            .IsRequired(false);

        builder.Property(image => image.DisplayOrder)
            .IsRequired();

        builder.Property(image => image.IsPrimary)
            .IsRequired();

        builder.Property(image => image.CreatedAtUtc)
            .IsRequired();

        // A product can have multiple images.
        builder.HasOne(image => image.Product)
            .WithMany(product => product.Images)
            .HasForeignKey(image => image.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(image => new
        {
            image.ProductId,
            image.DisplayOrder
        });

        // A product can have only one primary image.
        builder.HasIndex(image => image.ProductId)
            .IsUnique()
            .HasFilter("\"IsPrimary\" = TRUE");
    }
}
