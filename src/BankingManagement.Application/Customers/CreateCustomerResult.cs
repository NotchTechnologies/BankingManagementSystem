
namespace BankingManagement.Application.Customers.CreateCustomer;

public sealed record CreateCustomerResult(
    Guid CustomerId,
    string CustomerNumber,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Status,
    DateTimeOffset CreatedAt);
