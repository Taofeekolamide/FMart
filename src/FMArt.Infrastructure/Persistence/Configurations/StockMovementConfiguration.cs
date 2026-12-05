using FMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FMart.Infrastructure.Persistence.Configurations;

public sealed class StockMovementConfiguration
    : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("stock_movements");

        builder.HasKey(movement => movement.Id);

        builder.Property(movement => movement.Id)
            .ValueGeneratedNever();

        builder.Property(movement => movement.InventoryItemId)
            .IsRequired();

        builder.Property(movement => movement.MovementType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(movement => movement.Quantity)
            .IsRequired();

        builder.Property(movement => movement.QuantityBefore)
            .IsRequired();

        builder.Property(movement => movement.QuantityAfter)
            .IsRequired();

        builder.Property(movement => movement.Reference)
            .HasMaxLength(150)
            .IsRequired(false);

        builder.Property(movement => movement.Notes)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(movement => movement.CreatedAtUtc)
            .IsRequired();

        builder.HasOne(movement => movement.InventoryItem)
            .WithMany()
            .HasForeignKey(movement => movement.InventoryItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(movement => movement.InventoryItemId);

        builder.HasIndex(movement => movement.CreatedAtUtc);

        builder.HasIndex(movement => new
        {
            movement.InventoryItemId,
            movement.CreatedAtUtc
        });

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "ck_stock_movements_quantity",
                "\"Quantity\" > 0");

            table.HasCheckConstraint(
                "ck_stock_movements_quantity_before",
                "\"QuantityBefore\" >= 0");

            table.HasCheckConstraint(
                "ck_stock_movements_quantity_after",
                "\"QuantityAfter\" >= 0");
        });
    }
}
