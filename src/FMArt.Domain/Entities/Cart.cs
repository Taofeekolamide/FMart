namespace FMart.Domain.Entities;

public sealed class Cart
{
    public Guid Id { get; private set; }

    public Guid CustomerProfileId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public CustomerProfile CustomerProfile { get; private set; } = null!;

    public ICollection<CartItem> Items { get; private set; } = new List<CartItem>();

    private Cart() { }

    public static Cart Create(Guid customerProfileId)
    {
        if (customerProfileId == Guid.Empty)
        {
            throw new ArgumentException("Customer profile ID cannot be empty.", nameof(customerProfileId));
        }

        return new Cart
        {
            Id = Guid.NewGuid(),
            CustomerProfileId = customerProfileId,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void UpdateTimestamp()
    {
        UpdatedAtUtc = DateTime.UtcNow;
    }
}