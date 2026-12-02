using BankingManagement.Application.Abstractions;
using BankingManagement.Domain.ValueObjects;
using BankingManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BankingManagement.Infrastructure.Services;

public sealed class CustomerNumberGenerator : ICustomerNumberGenerator
{
    private readonly BankingManagementDbContext _context;

    public CustomerNumberGenerator(
        BankingManagementDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerNumber> GenerateAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql =
            """SELECT nextval('public.customer_number_sequence') AS "Value" """;

        var sequenceValue = await _context.Database
            .SqlQueryRaw<long>(sql)
            .SingleAsync(cancellationToken);

        var customerNumber = $"CUST{sequenceValue:D8}";

        return CustomerNumber.From(customerNumber);
    }
}