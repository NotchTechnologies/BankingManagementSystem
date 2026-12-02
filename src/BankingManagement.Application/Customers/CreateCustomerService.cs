
using BankingManagement.Application.Abstractions;
using BankingManagement.Domain.Entities;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.Application.Customers.CreateCustomer;

public sealed class CreateCustomerService
{
    private readonly ICustomerNumberGenerator _customerNumberGenerator;
    private readonly ICustomerRepository _customerRepository;

    public CreateCustomerService(
        ICustomerNumberGenerator customerNumberGenerator,
        ICustomerRepository customerRepository)
    {
        _customerNumberGenerator = customerNumberGenerator;
        _customerRepository = customerRepository;
    }

    public async Task<CreateCustomerResult> ExecuteAsync(
        CreateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var customerId = CustomerId.New();

        var customerNumber = await _customerNumberGenerator
            .GenerateAsync(cancellationToken);

        var email = EmailAddress.From(command.Email);

        var phoneNumber = PhoneNumber.From(command.PhoneNumber);

        var customer = Customer.Create(
            customerId,
            customerNumber,
            command.FirstName,
            command.LastName,
            email,
            phoneNumber);

        await _customerRepository.AddAsync(
            customer,
            cancellationToken);

        return new CreateCustomerResult(
            customer.Id.Value,
            customer.CustomerNumber.Value,
            customer.FirstName,
            customer.LastName,
            customer.Email.Value,
            customer.PhoneNumber.Value,
            customer.Status.ToString(),
            customer.CreatedAt);
    }
}
