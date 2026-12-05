namespace FMart.Domain.Entities;

public sealed class Category
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid? ParentCategoryId { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public Category? ParentCategory { get; private set; }

    public ICollection<Category> Subcategories { get; private set; } = new List<Category>();

    private Category() { }

    public static Category Create(string name, string slug, string? description = null, Guid? parentCategoryId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);

        if (parentCategoryId == Guid.Empty)
        {
            throw new ArgumentException("Parent category ID cannot be empty.", nameof(parentCategoryId));
        }

        return new Category
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Slug = slug.Trim().ToLowerInvariant(),
            Description = NormalizeOptionalValue(description),
            ParentCategoryId = parentCategoryId,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void UpdateDetails(string name, string slug, string? description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);

        Name = name.Trim();
        Slug = slug.Trim().ToLowerInvariant();
        Description = NormalizeOptionalValue(description);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ChangeParentCategory(Guid? parentCategoryId)
    {
        if (parentCategoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "Parent category ID cannot be empty.",
                nameof(parentCategoryId));
        }

        if (parentCategoryId == Id)
        {
            throw new InvalidOperationException(
                "A category cannot be its own parent.");
        }

        ParentCategoryId = parentCategoryId;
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

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
