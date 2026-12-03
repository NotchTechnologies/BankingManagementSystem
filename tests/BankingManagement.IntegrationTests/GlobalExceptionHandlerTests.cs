
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BankingManagement.IntegrationTests;

public sealed class GlobalExceptionHandlerTests
{

    [Fact]
    public async Task CreateCustomer_ShouldReturn400_WhenEmailIsInvalid()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();

        using var client = factory.CreateClient();
        var repository = factory.Repository
   ?? throw new InvalidOperationException(
       "Test repository was not initialized.");

        var request = new
        {
            FirstName = "Test",
            LastName = "Customer",
            Email = "invalid@@example.com",
            PhoneNumber = "+919876543210"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers", request);

        var responseBody = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseBody);
        var root = document.RootElement;

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, root.GetProperty("status").GetInt32());

        Assert.Equal(
            "One or more validation errors occurred.",
            root.GetProperty("title").GetString());

        Assert.True(root.TryGetProperty("errors", out var errors));

        Assert.True(
            errors.TryGetProperty("Email", out var emailErrors));

        Assert.Contains(
            emailErrors.EnumerateArray(),
            error => error.GetString()!
                .Contains("valid email address", StringComparison.OrdinalIgnoreCase));

        // Verify invalid request never reaches the repository.
        Assert.Equal(0, repository.AddCallCount);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn409_WhenOperationConflicts()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory(
            new InvalidOperationException("Sensitive internal message"));

        using var client = factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers", CreateValidRequest());

        var responseBody = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseBody);
        var root = document.RootElement;

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(409, root.GetProperty("status").GetInt32());
        Assert.Equal("Operation conflict", root.GetProperty("title").GetString());

        Assert.Equal(
            "The requested operation cannot be completed in the current state.",
            root.GetProperty("detail").GetString());

        Assert.DoesNotContain("Sensitive internal message", responseBody);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn500_WhenUnexpectedExceptionOccurs()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory(
            new Exception("Sensitive database connection details"));

        using var client = factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers", CreateValidRequest());

        var responseBody = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseBody);
        var root = document.RootElement;

        // Assert
        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        Assert.Equal(500, root.GetProperty("status").GetInt32());

        Assert.Equal(
            "Internal server error",
            root.GetProperty("title").GetString());

        Assert.Equal(
            "An unexpected error occurred. Please try again later.",
            root.GetProperty("detail").GetString());

        Assert.DoesNotContain(
            "Sensitive database connection details",
            responseBody);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn400_WhenFirstNameIsMissing()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var repository = factory.Repository
            ?? throw new InvalidOperationException(
                "Test repository was not initialized.");

        var request = new
        {
            FirstName = "",
            LastName = "Customer",
            Email = "test@example.com",
            PhoneNumber = "+919876543210"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers", request);

        var responseBody = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseBody);
        var root = document.RootElement;

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, root.GetProperty("status").GetInt32());

        Assert.True(root.TryGetProperty("errors", out var errors));
        Assert.True(errors.TryGetProperty("FirstName", out _));

        Assert.Equal(0, repository.AddCallCount);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn400_WhenEmailIsMissing()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var repository = factory.Repository
            ?? throw new InvalidOperationException(
                "Test repository was not initialized.");

        var request = new
        {
            FirstName = "Test",
            LastName = "Customer",
            Email = "",
            PhoneNumber = "+919876543210"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers", request);

        var responseBody = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseBody);
        var root = document.RootElement;

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, root.GetProperty("status").GetInt32());

        Assert.True(root.TryGetProperty("errors", out var errors));
        Assert.True(errors.TryGetProperty("Email", out _));

        Assert.Equal(0, repository.AddCallCount);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn400_WhenFirstNameExceeds100Characters()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var repository = factory.Repository
            ?? throw new InvalidOperationException(
                "Test repository was not initialized.");

        var request = new
        {
            FirstName = new string('A', 101),
            LastName = "Customer",
            Email = "test@example.com",
            PhoneNumber = "+919876543210"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers", request);

        var responseBody = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseBody);
        var root = document.RootElement;

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, root.GetProperty("status").GetInt32());

        Assert.True(root.TryGetProperty("errors", out var errors));
        Assert.True(errors.TryGetProperty("FirstName", out _));

        Assert.Equal(0, repository.AddCallCount);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn400_WhenPhoneNumberIsInvalid()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var repository = factory.Repository
            ?? throw new InvalidOperationException(
                "Test repository was not initialized.");

        var request = new
        {
            FirstName = "Test",
            LastName = "Customer",
            Email = "test@example.com",
            PhoneNumber = "12345"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers", request);

        var responseBody = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseBody);
        var root = document.RootElement;

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, root.GetProperty("status").GetInt32());

        Assert.Equal("Invalid request", root.GetProperty("title").GetString());

        Assert.Equal(0, repository.AddCallCount);
    }


    [Fact]
    public async Task UpdateCustomer_ShouldReturn400_WhenPhoneNumberIsMissing()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var repository = factory.Repository
            ?? throw new InvalidOperationException(
                "Test repository was not initialized.");

        var customerId = Guid.NewGuid();

        var request = new
        {
            FirstName = "Test",
            LastName = "Customer",
            Email = "test@example.com",
            PhoneNumber = ""
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/customers/{customerId}", request);

        var responseBody = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseBody);
        var root = document.RootElement;

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, root.GetProperty("status").GetInt32());

        Assert.True(root.TryGetProperty("errors", out var errors));
        Assert.True(errors.TryGetProperty("PhoneNumber", out _));

        // Validation must reject the request before repository access.
        Assert.Equal(0, repository.GetByIdCallCount);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturn400_WhenEmailIsInvalid()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var repository = factory.Repository
            ?? throw new InvalidOperationException(
                "Test repository was not initialized.");

        var customerId = Guid.NewGuid();

        var request = new
        {
            FirstName = "Test",
            LastName = "Customer",
            Email = "invalid@@example.com",
            PhoneNumber = "+919876543210"
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/customers/{customerId}", request);

        var responseBody = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseBody);
        var root = document.RootElement;

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, root.GetProperty("status").GetInt32());

        Assert.True(root.TryGetProperty("errors", out var errors));
        Assert.True(errors.TryGetProperty("Email", out _));

        Assert.Equal(0, repository.GetByIdCallCount);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
public async Task CreateCustomer_ShouldReturn400_WhenLastNameIsMissing()
{
    // Arrange
    using var factory = new CustomWebApplicationFactory();
    using var client = factory.CreateClient();

    var repository = factory.Repository
        ?? throw new InvalidOperationException(
            "Test repository was not initialized.");

    var request = new
    {
        FirstName = "Test",
        LastName = "",
        Email = "test@example.com",
        PhoneNumber = "+919876543210"
    };

    // Act
    var response = await client.PostAsJsonAsync(
        "/api/customers", request);

    var responseBody = await response.Content.ReadAsStringAsync();

    using var document = JsonDocument.Parse(responseBody);
    var root = document.RootElement;

    // Assert
    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    Assert.Equal(400, root.GetProperty("status").GetInt32());

    Assert.True(root.TryGetProperty("errors", out var errors));
    Assert.True(errors.TryGetProperty("LastName", out _));

    // Ensure the request never reaches the repository.
    Assert.Equal(0, repository.AddCallCount);
}

[Fact]
public async Task CreateCustomer_ShouldReturn400_WhenLastNameExceeds100Characters()
{
    // Arrange
    using var factory = new CustomWebApplicationFactory();
    using var client = factory.CreateClient();

    var repository = factory.Repository
        ?? throw new InvalidOperationException(
            "Test repository was not initialized.");

    var request = new
    {
        FirstName = "Test",
        LastName = new string('A', 101),
        Email = "test@example.com",
        PhoneNumber = "+919876543210"
    };

    // Act
    var response = await client.PostAsJsonAsync(
        "/api/customers", request);

    var responseBody = await response.Content.ReadAsStringAsync();

    using var document = JsonDocument.Parse(responseBody);
    var root = document.RootElement;

    // Assert
    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    Assert.Equal(400, root.GetProperty("status").GetInt32());

    Assert.True(root.TryGetProperty("errors", out var errors));
    Assert.True(errors.TryGetProperty("LastName", out _));

    Assert.Equal(0, repository.AddCallCount);
}

    //[Fact]
    // public async Task UpdateCustomer_ShouldReturn400_WhenPhoneNumberIsInvalid()
    // {
    //     // Arrange
    //     using var factory = new CustomWebApplicationFactory();
    //     using var client = factory.CreateClient();

    //     var repository = factory.Repository
    //         ?? throw new InvalidOperationException(
    //             "Test repository was not initialized.");

    //     var customerId = Guid.NewGuid();

    //     var request = new
    //     {
    //         FirstName = "Test",
    //         LastName = "Customer",
    //         Email = "test@example.com",
    //         PhoneNumber = "12345"
    //     };

    //     // Act
    //     var response = await client.PutAsJsonAsync(
    //         $"/api/customers/{customerId}", request);

    //     var responseBody = await response.Content.ReadAsStringAsync();

    //     using var document = JsonDocument.Parse(responseBody);
    //     var root = document.RootElement;

    //     // Assert
    //     Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    //     Assert.Equal(400, root.GetProperty("status").GetInt32());

    //     Assert.Equal("Invalid request", root.GetProperty("title").GetString());

    //     Assert.Equal(0, repository.GetByIdCallCount);
    //     Assert.Equal(0, repository.SaveChangesCallCount);
    // }

    private static object CreateValidRequest()
    {
        return new
        {
            FirstName = "Test",
            LastName = "Customer",
            Email = "test@example.com",
            PhoneNumber = "+919876543210"
        };
    }
}
