using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BankingManagement.Domain.ValueObjects
{
    public sealed record Currency
    {
         private Currency(string code, int decimalPlaces)
    {
        Code = code;
        DecimalPlaces = decimalPlaces;
    }

    public string Code { get; }

    public int DecimalPlaces { get; }

    public static Currency INR { get; } = new("INR", 2);
    public static Currency USD { get; } = new("USD", 2);
    public static Currency EUR { get; } = new("EUR", 2);
    public static Currency GBP { get; } = new("GBP", 2);
    public static Currency JPY { get; } = new("JPY", 0);
    public static Currency KWD { get; } = new("KWD", 3);

     public static Currency FromCode(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        return code.Trim().ToUpperInvariant() switch
        {
            "INR" => INR,
            "USD" => USD,
            "EUR" => EUR,
            "GBP" => GBP,
            "JPY" => JPY,
            "KWD" => KWD,

            _ => throw new ArgumentException(
                $"Unsupported currency: {code}",
                nameof(code))
        };
    }
    public override string ToString() => Code;

    }
}