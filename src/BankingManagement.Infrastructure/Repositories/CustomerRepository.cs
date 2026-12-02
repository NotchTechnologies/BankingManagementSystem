
using BankingManagement.Application.Abstractions;
using BankingManagement.Domain.Entities;
using BankingManagement.Domain.ValueObjects;
using BankingManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;



namespace BankingManagement.Infrastructure.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly BankingManagementDbContext _context;

    public CustomerRepository(BankingManagementDbContext context)
    {
        _context = context;
    }

    //post customer

    public async Task AddAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        await _context.Customers.AddAsync(customer, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    //get customer by Id

    public async Task<Customer?> GetByIdAsync(
        CustomerId customerId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(
                customer => customer.Id == customerId,
                cancellationToken);
    }

    //get customer by customer number

    public async Task<Customer?> GetByCustomerNumberAsync(
        CustomerNumber customerNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(
                customer => customer.CustomerNumber == customerNumber,
                cancellationToken);
    }

    //save changes
    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }


}
