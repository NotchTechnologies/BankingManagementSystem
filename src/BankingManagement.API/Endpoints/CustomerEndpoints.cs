
using BankingManagement.Application.Customers.CreateCustomer;
using BankingManagement.Application.Customers.GetCustomerById;
using BankingManagement.Application.Customers.GetCustomerByNumber;
using BankingManagement.Application.Customers.UpdateCustomer;

namespace BankingManagement.API.Endpoints;
public static class CustomerEndpoints
{
   public static IEndpointRouteBuilder MapCustomerEndpoints(
        this IEndpointRouteBuilder app)
    {

        //create customer end point
        var customers = app.MapGroup("/api/customers")
            .WithTags("Customers");

        customers.MapPost("/", async (
            CreateCustomerRequest request,
            CreateCustomerService service,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateCustomerCommand(
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber);

            var result = await service.ExecuteAsync(
                command,
                cancellationToken);

            return Results.Created(
                $"/api/customers/{result.CustomerId}",
                result);
        })
        .WithName("CreateCustomer")
        .WithSummary("Create a new customer")
        .Produces<CreateCustomerResult>(
            StatusCodes.Status201Created)
        .ProducesValidationProblem();

        //get customer end point by id
        customers.MapGet("/{customerId:guid}", async (
            Guid customerId,
            GetCustomerByIdService service,
            CancellationToken cancellationToken) =>
        {
            if (customerId == Guid.Empty)
            {
                return Results.BadRequest(
                    new { message = "Customer ID cannot be empty." });
            }
            var result = await service.ExecuteAsync(
                customerId,
                cancellationToken);

            if (result is null)
            {
                return Results.NotFound(
                    new { message = "Customer not found." });
            }

            return Results.Ok(result);
        })
        .WithName("GetCustomerById")
        .WithSummary("Get customer by internal customer ID")
        .Produces<GetCustomerByIdResult>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        //Get customer end point by customer number
        customers.MapGet("/number/{customerNumber}", async (
            string customerNumber,
            GetCustomerByNumberService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.ExecuteAsync(
                customerNumber,
                cancellationToken);

            if (result is null)
            {
                return Results.NotFound(
                    new { message = "Customer not found." });
            }

            return Results.Ok(result);
        })
        .WithName("GetCustomerByNumber")
        .WithSummary("Get customer by business customer number")
        .Produces<GetCustomerByNumberResult>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        //update customer end point

        // PUT: Update customer profile
        customers.MapPut("/{customerId:guid}", async (
            Guid customerId,
            UpdateCustomerRequest request,
            UpdateCustomerService service,
            CancellationToken cancellationToken) =>
        {
            if (customerId == Guid.Empty)
            {
                return Results.BadRequest(
                    new { message = "Customer ID cannot be empty." });
            }

            var command = new UpdateCustomerCommand(
                customerId,
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber);

            var result = await service.ExecuteAsync(
                command,
                cancellationToken);

            if (result is null)
            {
                return Results.NotFound(
                    new { message = "Customer not found." });
            }

            return Results.Ok(result);
        })
        .WithName("UpdateCustomer")
        .WithSummary("Update customer profile")
        .Produces<UpdateCustomerResult>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);
        return app;
    }
}
public sealed record CreateCustomerRequest(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber);
public sealed record UpdateCustomerRequest(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber);