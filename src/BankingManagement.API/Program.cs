
using BankingManagement.API.Endpoints;
using BankingManagement.Application.Customers.CreateCustomer;
using BankingManagement.Infrastructure;
using BankingManagement.Application.Customers.GetCustomerById;
using BankingManagement.Application.Customers.GetCustomerByNumber;
using BankingManagement.Application.Customers.UpdateCustomer;

var builder = WebApplication.CreateBuilder(args);

// Infrastructure services
builder.Services.AddInfrastructure(builder.Configuration);

// Application services
builder.Services.AddScoped<CreateCustomerService>();
builder.Services.AddScoped<GetCustomerByIdService>();
builder.Services.AddScoped<GetCustomerByNumberService>();
builder.Services.AddScoped<UpdateCustomerService>();

// OpenAPI document generation
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Generate OpenAPI JSON
    app.MapOpenApi();

    // Enable Swagger UI
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Banking Management API v1");

        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// Register API endpoints
app.MapCustomerEndpoints();

app.Run();
