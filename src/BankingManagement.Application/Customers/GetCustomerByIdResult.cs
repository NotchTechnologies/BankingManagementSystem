
namespace BankingManagement.Application.Customers.GetCustomerById;

public sealed record GetCustomerByIdResult(
    Guid CustomerId,
    string CustomerNumber,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
