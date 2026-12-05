using FMart.Domain.Enums;

namespace FMart.Domain.Entities;

public sealed class StockMovement
{
    public Guid Id { get; private set; }

    public Guid InventoryItemId { get; private set; }

    public StockMovementType MovementType { get; private set; }

    public int Quantity { get; private set; }

    public int QuantityBefore { get; private set; }

    public int QuantityAfter { get; private set; }

    public string? Reference { get; private set; }

    public string? Notes { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public InventoryItem InventoryItem { get; private set; } = null!;

    private StockMovement() { }

    public static StockMovement Create(Guid inventoryItemId, StockMovementType movementType, int quantity, int quantityBefore, int quantityAfter,
        string? reference = null,
        string? notes = null)
    {
        if (inventoryItemId == Guid.Empty)
        {
            throw new ArgumentException("Inventory item ID cannot be empty.", nameof(inventoryItemId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Movement quantity must be greater than zero.");
        }

        if (quantityBefore < 0 || quantityAfter < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantityBefore),
                "Stock quantities cannot be negative.");
        }

        if (!Enum.IsDefined(movementType))
        {
            throw new ArgumentOutOfRangeException(
                nameof(movementType),
                "Invalid stock movement type.");
        }

        return new StockMovement
        {
            Id = Guid.NewGuid(),
            InventoryItemId = inventoryItemId,
            MovementType = movementType,
            Quantity = quantity,
            QuantityBefore = quantityBefore,
            QuantityAfter = quantityAfter,
            Reference = NormalizeOptionalValue(reference),
            Notes = NormalizeOptionalValue(notes),
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
