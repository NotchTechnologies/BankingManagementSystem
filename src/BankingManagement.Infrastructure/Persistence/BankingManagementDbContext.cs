using BankingManagement.Domain.Entities;
using BankingManagement.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace BankingManagement.Infrastructure.Persistence;

public sealed class BankingManagementDbContext : DbContext
{
    public BankingManagementDbContext(
        DbContextOptions<BankingManagementDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasSequence<long>(
                "customer_number_sequence",
                schema: "public")
            .StartsAt(1)
            .IncrementsBy(1);

        modelBuilder.ApplyConfiguration(
            new CustomerConfiguration());
    }
}