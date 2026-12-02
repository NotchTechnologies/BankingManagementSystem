using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BankingManagement.Domain.ValueObjects
{
    public sealed class PhoneNumber : IEquatable<PhoneNumber>
    {
        public string Value { get; }

        private PhoneNumber(string value)
        {
            Value = value;
        }

        public static PhoneNumber From(string value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);

            var input = value.Trim();

            // International numbers must start with +
            if (!input.StartsWith('+'))
            {
                throw new ArgumentException(
                    "Phone number must include an international country code.",
                    nameof(value));
            }

            // Allow common formatting characters only.
            foreach (var character in input)
            {
                if (!char.IsAsciiDigit(character) &&
                    character != '+' &&
                    character != ' ' &&
                    character != '-' &&
                    character != '(' &&
                    character != ')')
                {
                    throw new ArgumentException(
                        "Phone number contains invalid characters.",
                        nameof(value));
                }
            }

            // Remove formatting characters.
            var digits = new string(input
                .Where(char.IsAsciiDigit)
                .ToArray());

            // E.164: maximum 15 digits; first digit cannot be zero.
            if (digits.Length is < 1 or > 15 ||
                digits[0] == '0' ||
                input.Count(c => c == '+') != 1)
            {
                throw new ArgumentException(
                    "Phone number must follow international E.164 format.",
                    nameof(value));
            }

            return new PhoneNumber($"+{digits}");
        }

        public bool Equals(PhoneNumber? other)
        {
            return other is not null &&
                   Value == other.Value;
        }

        public override bool Equals(object? obj)
        {
            return obj is PhoneNumber other && Equals(other);
        }

        public override int GetHashCode()
        {
            return StringComparer.Ordinal.GetHashCode(Value);
        }

        public static bool operator ==(
            PhoneNumber? left, PhoneNumber? right)
        {
            return EqualityComparer<PhoneNumber>.Default.Equals(
                left, right);
        }

        public static bool operator !=(
            PhoneNumber? left, PhoneNumber? right)
        {
            return !(left == right);
        }

        public override string ToString() => Value;
    }
}