using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BankingManagement.Domain.ValueObjects
{
    public sealed class EmailAddress : IEquatable<EmailAddress>
    {
        public string Value { get; }

        private EmailAddress(string value)
        {
            Value = value;
        }

        public static EmailAddress From(string value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);

            var normalizedValue = value.Trim().ToLowerInvariant();

            if (normalizedValue.Length > 254 ||
                !System.Net.Mail.MailAddress.TryCreate(
                    normalizedValue, out var address) ||
                !string.Equals(
                    address.Address,
                    normalizedValue,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Invalid email address.",
                    nameof(value));
            }

            return new EmailAddress(normalizedValue);
        }

        public bool Equals(EmailAddress? other)
        {
            return other is not null &&
                   Value == other.Value;
        }

        public override bool Equals(object? obj)
        {
            return obj is EmailAddress other && Equals(other);
        }

        public override int GetHashCode()
        {
            return StringComparer.Ordinal.GetHashCode(Value);
        }

        public static bool operator ==(
            EmailAddress? left, EmailAddress? right)
        {
            return EqualityComparer<EmailAddress>.Default.Equals(
                left, right);
        }

        public static bool operator !=(
            EmailAddress? left, EmailAddress? right)
        {
            return !(left == right);
        }

        public override string ToString() => Value;
    }
}