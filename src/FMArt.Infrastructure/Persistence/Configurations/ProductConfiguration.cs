using FMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FMart.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration
    : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(product => product.Id);

        builder.Property(product => product.Id)
            .ValueGeneratedNever();

        builder.Property(product => product.CategoryId)
            .IsRequired();

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(product => product.Slug)
            .IsRequired()
            .HasMaxLength(220);

        builder.HasIndex(product => product.Slug)
            .IsUnique();

        builder.Property(product => product.SKU)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(product => product.SKU)
            .IsUnique();

        builder.Property(product => product.Description)
            .IsRequired()
            .HasMaxLength(5000);

        builder.Property(product => product.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(product => product.DiscountPrice)
            .HasPrecision(18, 2)
            .IsRequired(false);

        builder.Property(product => product.IsActive)
            .IsRequired();

        builder.Property(product => product.IsFeatured)
            .IsRequired();

        builder.Property(product => product.CreatedAtUtc)
            .IsRequired();

        builder.Property(product => product.UpdatedAtUtc)
            .IsRequired(false);

        // A category can contain multiple products.
        builder.HasOne(product => product.Category)
            .WithMany()
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(product => product.CategoryId);

        builder.HasIndex(product => new
        {
            product.IsActive,
            product.IsFeatured
        });
    }
}
