using FMart.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace FMart.Infrastructure.Services;

public sealed class UserPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<object> _passwordHasher = new();

    public string HashPassword(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        return _passwordHasher.HashPassword(new object(), password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        var result = _passwordHasher.VerifyHashedPassword(new object(), passwordHash, password);

        return result != PasswordVerificationResult.Failed;
    }
}