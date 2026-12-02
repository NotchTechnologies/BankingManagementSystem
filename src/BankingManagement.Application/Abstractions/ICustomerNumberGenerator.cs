using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.Application.Abstractions
{
    public interface ICustomerNumberGenerator
    {
        Task<CustomerNumber> GenerateAsync(
        CancellationToken cancellationToken = default);
    }
}