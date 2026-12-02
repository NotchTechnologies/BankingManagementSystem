using BankingManagement.Application.Abstractions;
using BankingManagement.Infrastructure.Persistence;
using BankingManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BankingManagement.Infrastructure.Repositories;

namespace BankingManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string 'DefaultConnection' was not found.");
        services.AddDbContext<BankingManagementDbContext>(options =>
            options.UseNpgsql(connectionString));
        services.AddScoped<
            ICustomerNumberGenerator,
            CustomerNumberGenerator>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        return services;
    }
}