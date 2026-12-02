using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BankingManagement.Domain.ValueObjects
{
    public sealed class CustomerId : IEquatable<CustomerId>
    {
        public Guid Value { get; }

        private CustomerId(Guid value)
        {
            Value = value;
        }

        public static CustomerId New()
        {
            return new CustomerId(Guid.NewGuid());
        }

        public static CustomerId From(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException(
                    "Customer ID cannot be an empty GUID.",
                    nameof(value));
            }

            return new CustomerId(value);
        }

        public bool Equals(CustomerId? other)
        {
            return other is not null && Value == other.Value;
        }

        public override bool Equals(object? obj)
        {
            return obj is CustomerId other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public static bool operator ==(
            CustomerId? left, CustomerId? right)
        {
            return EqualityComparer<CustomerId>.Default.Equals(left, right);
        }

        public static bool operator !=(
            CustomerId? left, CustomerId? right)
        {
            return !(left == right);
        }
    }
}