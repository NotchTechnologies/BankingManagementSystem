
using BankingManagement.API;
using BankingManagement.Application.Abstractions;
using BankingManagement.IntegrationTests.Fakes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BankingManagement.IntegrationTests;

public sealed class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly Exception _repositoryException;

    public FakeCustomerRepository? Repository { get; private set; }

    public CustomWebApplicationFactory(
        Exception? repositoryException = null)
    {
        _repositoryException = repositoryException
            ?? new InvalidOperationException(
                "Test repository exception.");
    }

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ICustomerNumberGenerator>();
            services.RemoveAll<ICustomerRepository>();

            services.AddScoped<
                ICustomerNumberGenerator,
                FakeCustomerNumberGenerator>();

            Repository = new FakeCustomerRepository(
                _repositoryException);

            services.AddSingleton<ICustomerRepository>(Repository);
        });
    }
}
