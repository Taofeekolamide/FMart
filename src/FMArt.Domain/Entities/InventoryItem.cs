namespace FMart.Domain.Entities;

public sealed class InventoryItem
{
    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public int QuantityOnHand { get; private set; }

    public int QuantityReserved { get; private set; }

    public int AvailableQuantity => QuantityOnHand - QuantityReserved;

    public int ReorderLevel { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public Product Product { get; private set; } = null!;

    private InventoryItem()
    {
    }

    public static InventoryItem Create(Guid productId, int reorderLevel = 5)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException("Product ID cannot be empty.", nameof(productId));
        }

        if (reorderLevel < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reorderLevel), "Reorder level cannot be negative.");
        }

        return new InventoryItem
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            QuantityOnHand = 0,
            QuantityReserved = 0,
            ReorderLevel = reorderLevel,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Stock quantity must be greater than zero.");
        }

        QuantityOnHand = checked(QuantityOnHand + quantity);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Stock quantity must be greater than zero.");
        }

        if (quantity > AvailableQuantity)
        {
            throw new InvalidOperationException("Insufficient available stock.");
        }

        QuantityOnHand -= quantity;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ReserveStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Reservation quantity must be greater than zero.");
        }

        if (quantity > AvailableQuantity)
        {
            throw new InvalidOperationException("Insufficient available stock to reserve.");
        }

        QuantityReserved += quantity;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ReleaseReservedStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Release quantity must be greater than zero.");
        }

        if (quantity > QuantityReserved)
        {
            throw new InvalidOperationException("Cannot release more stock than is reserved.");
        }

        QuantityReserved -= quantity;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ConfirmReservedStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Confirmed quantity must be greater than zero.");
        }

        if (quantity > QuantityReserved)
        {
            throw new InvalidOperationException("Cannot confirm more stock than is reserved.");
        }

        QuantityReserved -= quantity;
        QuantityOnHand -= quantity;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateReorderLevel(int reorderLevel)
    {
        if (reorderLevel < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reorderLevel), "Reorder level cannot be negative.");
        }

        ReorderLevel = reorderLevel;

        UpdatedAtUtc = DateTime.UtcNow;
    }
}
