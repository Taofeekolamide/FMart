using FMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FMart.Infrastructure.Persistence.Configurations;

public sealed class InventoryItemConfiguration
    : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> builder)
    {
        builder.ToTable("inventory_items");

        builder.HasKey(item => item.Id);

        builder.Property(item => item.Id)
            .ValueGeneratedNever();

        builder.Property(item => item.ProductId)
            .IsRequired();

        builder.HasIndex(item => item.ProductId)
            .IsUnique();

        builder.Property(item => item.QuantityOnHand)
            .IsRequired();

        builder.Property(item => item.QuantityReserved)
            .IsRequired();

        builder.Ignore(item => item.AvailableQuantity);

        builder.Property(item => item.ReorderLevel)
            .IsRequired();

        builder.Property(item => item.CreatedAtUtc)
            .IsRequired();

        builder.Property(item => item.UpdatedAtUtc)
            .IsRequired(false);

        builder.HasOne(item => item.Product)
            .WithOne()
            .HasForeignKey<InventoryItem>(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Database-level protection against invalid quantities.
        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "ck_inventory_items_quantity_on_hand",
                "\"QuantityOnHand\" >= 0");

            table.HasCheckConstraint(
                "ck_inventory_items_quantity_reserved",
                "\"QuantityReserved\" >= 0");

            table.HasCheckConstraint(
                "ck_inventory_items_reserved_not_above_on_hand",
                "\"QuantityReserved\" <= \"QuantityOnHand\"");

            table.HasCheckConstraint(
                "ck_inventory_items_reorder_level",
                "\"ReorderLevel\" >= 0");
        });
    }
}
