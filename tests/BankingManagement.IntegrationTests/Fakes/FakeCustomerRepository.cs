using BankingManagement.Application.Abstractions;
using BankingManagement.Domain.Entities;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.IntegrationTests.Fakes;

public sealed class FakeCustomerRepository : ICustomerRepository
{
    private readonly Exception _exception;

    public FakeCustomerRepository(Exception exception)
    {
        _exception = exception;
    }

    public Task AddAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        return Task.FromException(_exception);
    }

    public Task<Customer?> GetByIdAsync(
        CustomerId customerId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromException<Customer?>(_exception);
    }

    public Task<Customer?> GetByCustomerNumberAsync(
        CustomerNumber customerNumber,
        CancellationToken cancellationToken = default)
    {
        return Task.FromException<Customer?>(_exception);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromException(_exception);
    }
}