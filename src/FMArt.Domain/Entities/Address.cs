namespace FMart.Domain.Entities;

public sealed class Address
{
    public Guid Id { get; private set; }

    public Guid CustomerProfileId { get; private set; }

    public string RecipientName { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public string AddressLine1 { get; private set; } = string.Empty;

    public string? AddressLine2 { get; private set; }

    public string City { get; private set; } = string.Empty;

    public string State { get; private set; } = string.Empty;

    public string Country { get; private set; } = "Nigeria";

    public string? PostalCode { get; private set; }

    public bool IsDefault { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public CustomerProfile CustomerProfile { get; private set; } = null!;

    private Address() { }

    public static Address Create(
        Guid customerProfileId,
        string recipientName,
        string phoneNumber,
        string addressLine1,
        string city,
        string state,
        string country = "Nigeria",
        string? addressLine2 = null,
        string? postalCode = null)
    {
        if (customerProfileId == Guid.Empty)
        {
            throw new ArgumentException("Customer profile ID cannot be empty.", nameof(customerProfileId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(recipientName);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(addressLine1);
        ArgumentException.ThrowIfNullOrWhiteSpace(city);
        ArgumentException.ThrowIfNullOrWhiteSpace(state);
        ArgumentException.ThrowIfNullOrWhiteSpace(country);

        return new Address
        {
            Id = Guid.NewGuid(),
            CustomerProfileId = customerProfileId,
            RecipientName = recipientName.Trim(),
            PhoneNumber = phoneNumber.Trim(),
            AddressLine1 = addressLine1.Trim(),
            AddressLine2 = NormalizeOptionalValue(addressLine2),
            City = city.Trim(),
            State = state.Trim(),
            Country = country.Trim(),
            PostalCode = NormalizeOptionalValue(postalCode),
            IsDefault = false,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void UpdateDeliveryInformation(string recipientName, string phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recipientName);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

        RecipientName = recipientName.Trim();
        PhoneNumber = phoneNumber.Trim();

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateAddress(
        string addressLine1,
        string? addressLine2,
        string city,
        string state,
        string country,
        string? postalCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(addressLine1);
        ArgumentException.ThrowIfNullOrWhiteSpace(city);
        ArgumentException.ThrowIfNullOrWhiteSpace(state);
        ArgumentException.ThrowIfNullOrWhiteSpace(country);

        AddressLine1 = addressLine1.Trim();
        AddressLine2 = NormalizeOptionalValue(addressLine2);
        City = city.Trim();
        State = state.Trim();
        Country = country.Trim();
        PostalCode = NormalizeOptionalValue(postalCode);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetAsDefault()
    {
        if (IsDefault)
        {
            return;
        }

        IsDefault = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RemoveAsDefault()
    {
        if (!IsDefault)
        {
            return;
        }

        IsDefault = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}