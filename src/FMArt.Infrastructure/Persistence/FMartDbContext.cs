using FMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FMart.Infrastructure.Persistence;

public sealed class FMartDbContext : DbContext
{
    public FMartDbContext(DbContextOptions<FMartDbContext> options) : base(options)
    {
    }

    // Identity and Customer
    public DbSet<User> Users => Set<User>();

    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();

    public DbSet<Address> Addresses => Set<Address>();

    // Product Catalog
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductImage> ProductImages => Set<ProductImage>();

    // Inventory Management
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();

    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    // Shopping Cart
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FMartDbContext).Assembly);
    }
}