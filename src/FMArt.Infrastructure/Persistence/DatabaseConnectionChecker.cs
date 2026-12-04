using Microsoft.EntityFrameworkCore;

namespace FMart.Infrastructure.Persistence;

public sealed class DatabaseConnectionChecker(FMartDbContext dbContext)
{
    public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Database.CanConnectAsync(cancellationToken);
    }
}
