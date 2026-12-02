using BankingManagement.Domain.Entities;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.Application.Abstractions;

public interface ICustomerRepository
{
    Task AddAsync(
        Customer customer,
        CancellationToken cancellationToken = default);

    Task<Customer?> GetByIdAsync(
        CustomerId customerId,
        CancellationToken cancellationToken = default);

    Task<Customer?> GetByCustomerNumberAsync(
    CustomerNumber customerNumber,
    CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);

    // Task<bool> ExistsByEmailAsync(
    //     EmailAddress email,
    //     CancellationToken cancellationToken = default);
}