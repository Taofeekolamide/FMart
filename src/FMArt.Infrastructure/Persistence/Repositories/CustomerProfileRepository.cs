using FMart.Application.Common.Interfaces;
using FMart.Domain.Entities;

namespace FMart.Infrastructure.Persistence.Repositories;

public sealed class CustomerProfileRepository : ICustomerProfileRepository
{
    private readonly FMartDbContext _context;

    public CustomerProfileRepository(FMartDbContext context)
    {
        _context = context;
    }

    public void Add(CustomerProfile customerProfile)
    {
        _context.CustomerProfiles.Add(customerProfile);
    }
}