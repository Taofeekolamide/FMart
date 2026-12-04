namespace FMart.Domain.Entities;

public sealed class CustomerProfile
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string? PhoneNumber { get; private set; }

    public DateOnly? DateOfBirth { get; private set; }

    public string? Gender { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public User User { get; private set; } = null!;

    public ICollection<Address> Addresses { get; private set; } = new List<Address>();

    private CustomerProfile()
    {
    }

    public static CustomerProfile Create(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));
        }

        return new CustomerProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void UpdatePhoneNumber(string? phoneNumber)
    {
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber)
            ? null
            : phoneNumber.Trim();

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdatePersonalInformation(DateOnly? dateOfBirth, string? gender)
    {
        DateOfBirth = dateOfBirth;

        Gender = string.IsNullOrWhiteSpace(gender)
            ? null
            : gender.Trim();

        UpdatedAtUtc = DateTime.UtcNow;
    }
}