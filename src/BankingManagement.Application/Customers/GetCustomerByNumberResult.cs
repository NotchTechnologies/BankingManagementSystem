
namespace BankingManagement.Application.Customers.GetCustomerByNumber;

public sealed record GetCustomerByNumberResult(
    Guid CustomerId,
    string CustomerNumber,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
