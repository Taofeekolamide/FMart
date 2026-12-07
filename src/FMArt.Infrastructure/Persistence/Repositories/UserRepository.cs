using FMart.Application.Common.Interfaces;
using FMart.Domain.Entities;
using FMart.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FMart.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly FMartDbContext _context;

    public UserRepository(FMartDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return await _context.Users.AsNoTracking().AnyAsync(user => user.Email == normalizedEmail, cancellationToken);
    }

    public async Task<bool> ExistsByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        var normalizedUserName = userName.Trim().ToLower();

        return await _context.Users.AsNoTracking().AnyAsync(user => user.UserName.ToLower() == normalizedUserName, cancellationToken);
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
    }
}