
using BankingManagement.Application.Abstractions;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.Application.Customers.UpdateCustomer;

public sealed class UpdateCustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public UpdateCustomerService(
        ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<UpdateCustomerResult?> ExecuteAsync(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var customerId = CustomerId.From(command.CustomerId);

        var customer = await _customerRepository.GetByIdAsync(
            customerId,
            cancellationToken);

        if (customer is null)
        {
            return null;
        }

        var email = EmailAddress.From(command.Email);
        var phoneNumber = PhoneNumber.From(command.PhoneNumber);

        customer.UpdateName(
            command.FirstName,
            command.LastName);

        customer.UpdateEmail(email);

        customer.UpdatePhoneNumber(phoneNumber);

        await _customerRepository.SaveChangesAsync(
            cancellationToken);

        return new UpdateCustomerResult(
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
