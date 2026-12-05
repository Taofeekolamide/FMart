namespace FMart.Domain.Entities;

public sealed class Product
{
    public Guid Id { get; private set; }

    public Guid CategoryId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string SKU { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public decimal? DiscountPrice { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool IsFeatured { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public Category Category { get; private set; } = null!;

    public ICollection<ProductImage> Images { get; private set; } = new List<ProductImage>();

    private Product() { }

    public static Product Create(Guid categoryId, string name, string slug, string sku, string description, decimal price, decimal? discountPrice = null)
    {
        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException("Category ID cannot be empty.", nameof(categoryId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Product price must be greater than zero.");
        }

        if (discountPrice.HasValue && (discountPrice.Value <= 0 || discountPrice.Value >= price))
        {
            throw new ArgumentOutOfRangeException(
                nameof(discountPrice),
                "Discount price must be greater than zero and lower than the original price.");
        }

        return new Product
        {
            Id = Guid.NewGuid(),
            CategoryId = categoryId,
            Name = name.Trim(),
            Slug = slug.Trim().ToLowerInvariant(),
            SKU = sku.Trim().ToUpperInvariant(),
            Description = description.Trim(),
            Price = price,
            DiscountPrice = discountPrice,
            IsActive = true,
            IsFeatured = false,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void UpdateDetails(string name, string slug, string sku, string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        Name = name.Trim();
        Slug = slug.Trim().ToLowerInvariant();
        SKU = sku.Trim().ToUpperInvariant();
        Description = description.Trim();

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdatePrice(decimal price, decimal? discountPrice)
    {
        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                "Product price must be greater than zero.");
        }

        if (discountPrice.HasValue &&
            (discountPrice.Value <= 0 || discountPrice.Value >= price))
        {
            throw new ArgumentOutOfRangeException(
                nameof(discountPrice),
                "Discount price must be greater than zero and lower than the original price.");
        }

        Price = price;
        DiscountPrice = discountPrice;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ChangeCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "Category ID cannot be empty.",
                nameof(categoryId));
        }

        CategoryId = categoryId;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetAsFeatured()
    {
        IsFeatured = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RemoveFromFeatured()
    {
        IsFeatured = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (IsActive) return;

        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive) return;

        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}