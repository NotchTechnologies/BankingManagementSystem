
namespace BankingManagement.Application.Customers.UpdateCustomer;

public sealed record UpdateCustomerResult(
    Guid CustomerId,
    string CustomerNumber,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
