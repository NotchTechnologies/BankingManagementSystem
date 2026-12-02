
using BankingManagement.Application.Abstractions;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.Application.Customers.GetCustomerByNumber;

public sealed class GetCustomerByNumberService
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerByNumberService(
        ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<GetCustomerByNumberResult?> ExecuteAsync(
        string customerNumber,
        CancellationToken cancellationToken = default)
    {
        var number = CustomerNumber.From(customerNumber);

        var customer = await _customerRepository
            .GetByCustomerNumberAsync(number, cancellationToken);

        if (customer is null)
        {
            return null;
        }

        return new GetCustomerByNumberResult(
            customer.Id.Value,
            customer.CustomerNumber.Value,
            customer.FirstName,
            customer.LastName,
            customer.Email.Value,
            customer.PhoneNumber.Value,
            customer.Status.ToString(),
            customer.CreatedAt,
            customer.UpdatedAt);
    }
}
