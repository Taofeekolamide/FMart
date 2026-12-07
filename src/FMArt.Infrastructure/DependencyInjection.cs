using FMart.Application.Common.Interfaces;
using FMart.Infrastructure.Persistence;
using FMart.Infrastructure.Persistence.Repositories;
using FMart.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FMart.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FMartDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
        );

        services.AddScoped<DatabaseConnectionChecker>();

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<ICustomerProfileRepository, CustomerProfileRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IPasswordHasher, UserPasswordHasher>();

        return services;
    }
}
