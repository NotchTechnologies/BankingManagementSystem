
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

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var root = document.RootElement;

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, root.GetProperty("status").GetInt32());
        Assert.Equal("Invalid request", root.GetProperty("title").GetString());
        Assert.Equal(
            "One or more request values are invalid.",
            root.GetProperty("detail").GetString());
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
