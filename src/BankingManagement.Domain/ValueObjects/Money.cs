using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BankingManagement.Domain.ValueObjects
{
    public sealed record Money
    {
        private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }

    public Currency Currency { get; }

     public static Money Create(decimal amount, Currency currency)
    {
        ArgumentNullException.ThrowIfNull(currency);

        var roundedAmount = decimal.Round(
            amount,
            currency.DecimalPlaces,
            MidpointRounding.ToEven);

        if (amount != roundedAmount)
        {
            throw new ArgumentException(
                $"Amount cannot have more than " +
                $"{currency.DecimalPlaces} decimal places " +
                $"for {currency.Code}.",
                nameof(amount));
        }

        return new Money(amount, currency);
    }

    public static Money Zero(Currency currency)
        => Create(0m, currency);

        public Money Add(Money other)
    {
        EnsureSameCurrency(other);

        return Create(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);

        return Create(Amount - other.Amount, Currency);
    }

      private void EnsureSameCurrency(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (Currency != other.Currency)
        {
            throw new InvalidOperationException(
                $"Cannot perform arithmetic between " +
                $"{Currency.Code} and {other.Currency.Code}.");
        }
    }

     public static Money operator +(Money left, Money right)
        => left.Add(right);

    public static Money operator -(Money left, Money right)
        => left.Subtract(right);

    public override string ToString()
        => $"{Currency.Code} {Amount.ToString($"F{Currency.DecimalPlaces}")}";

        
    }
}