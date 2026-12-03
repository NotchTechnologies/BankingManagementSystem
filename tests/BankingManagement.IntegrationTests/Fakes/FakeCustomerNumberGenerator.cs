
using BankingManagement.Application.Abstractions;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.IntegrationTests.Fakes;

public sealed class FakeCustomerNumberGenerator : ICustomerNumberGenerator
{
    public Task<CustomerNumber> GenerateAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            CustomerNumber.From("CUST00000001"));
    }
}
