namespace FMart.Domain.Entities;

public sealed class ProductImage
{
    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public string ImageUrl { get; private set; } = string.Empty;

    public string StorageKey { get; private set; } = string.Empty;

    public string? AltText { get; private set; }

    public int DisplayOrder { get; private set; }

    public bool IsPrimary { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public Product Product { get; private set; } = null!;

    private ProductImage()
    {
    }

    public static ProductImage Create(
        Guid productId,
        string imageUrl,
        string storageKey,
        string? altText = null,
        int displayOrder = 0,
        bool isPrimary = false)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException("Product ID cannot be empty.", nameof(productId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(imageUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(storageKey);

        if (displayOrder < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(displayOrder), "Display order cannot be negative.");
        }

        return new ProductImage
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            ImageUrl = imageUrl.Trim(),
            StorageKey = storageKey.Trim(),
            AltText = NormalizeOptionalValue(altText),
            DisplayOrder = displayOrder,
            IsPrimary = isPrimary,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void UpdateDetails(
        string imageUrl,
        string storageKey,
        string? altText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imageUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(storageKey);

        ImageUrl = imageUrl.Trim();
        StorageKey = storageKey.Trim();
        AltText = NormalizeOptionalValue(altText);
    }

    public void ChangeDisplayOrder(int displayOrder)
    {
        if (displayOrder < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(displayOrder),
                "Display order cannot be negative.");
        }

        DisplayOrder = displayOrder;
    }

    public void SetAsPrimary()
    {
        IsPrimary = true;
    }

    public void RemoveAsPrimary()
    {
        IsPrimary = false;
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
