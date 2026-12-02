using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BankingManagement.Domain.ValueObjects
{
    public sealed class CustomerNumber : IEquatable<CustomerNumber>
    {
        public string Value { get; }

        private CustomerNumber(string value)
        {
            Value = value;
        }

        public static CustomerNumber From(string value)
        {
            ArgumentNullException.ThrowIfNull(value);

            if (value.Length != 12 ||
                !value.StartsWith("CUST", StringComparison.Ordinal) ||
                !value[4..].All(char.IsAsciiDigit))
            {
                throw new ArgumentException(
                    "Customer number must follow the format CUST followed by 8 digits.",
                    nameof(value));
            }

            return new CustomerNumber(value);
        }

        public bool Equals(CustomerNumber? other)
        {
            return other is not null && Value == other.Value;
        }

        public override bool Equals(object? obj)
        {
            return obj is CustomerNumber other && Equals(other);
        }

        public override int GetHashCode()
        {
            return StringComparer.Ordinal.GetHashCode(Value);
        }

        public override string ToString() => Value;
    }
}