using FMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FMart.Infrastructure.Persistence;

public sealed class FMartDbContext : DbContext
{
    public FMartDbContext(DbContextOptions<FMartDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();

    public DbSet<Address> Addresses => Set<Address>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FMartDbContext).Assembly);
    }
}