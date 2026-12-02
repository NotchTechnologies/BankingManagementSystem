
using BankingManagement.Application.Abstractions;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.Application.Customers.GetCustomerById;

public sealed class GetCustomerByIdService
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerByIdService(
        ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<GetCustomerByIdResult?> ExecuteAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var id = CustomerId.From(customerId);

        var customer = await _customerRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (customer is null)
        {
            return null;
        }

        return new GetCustomerByIdResult(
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
