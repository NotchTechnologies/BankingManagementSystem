using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.UnitTests.ValueObjects
{
    public class EmailAddressTests
    {
        [Theory]
        [InlineData("user@example.com")]
        [InlineData("john.doe@gmail.com")]
        [InlineData("user123@company.in")]
        public void From_ShouldCreateEmail_WhenValid(string value)
        {
            var email = EmailAddress.From(value);

            Assert.Equal(value, email.Value);
        }

        [Fact]
        public void From_ShouldNormalizeEmailToLowercase()
        {
            var email = EmailAddress.From("John.Doe@GMAIL.COM");

            Assert.Equal("john.doe@gmail.com", email.Value);
        }

        [Fact]
        public void From_ShouldTrimWhitespace()
        {
            var email = EmailAddress.From("  user@example.com  ");

            Assert.Equal("user@example.com", email.Value);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("invalid-email")]
        [InlineData("@example.com")]
        [InlineData("user@")]
        [InlineData("user@example..com")]
        public void From_ShouldThrowException_WhenInvalid(string value)
        {
            Assert.Throws<ArgumentException>(
                () => EmailAddress.From(value));
        }

        [Fact]
        public void From_ShouldThrowException_WhenNull()
        {
            Assert.Throws<ArgumentNullException>(
                () => EmailAddress.From(null!));
        }

        [Fact]
        public void EmailAddresses_ShouldBeEqual_WhenValuesAreSame()
        {
            var first = EmailAddress.From("user@example.com");
            var second = EmailAddress.From("USER@EXAMPLE.COM");

            Assert.Equal(first, second);
        }

        [Fact]
        public void ToString_ShouldReturnEmailValue()
        {
            var email = EmailAddress.From("user@example.com");

            Assert.Equal("user@example.com", email.ToString());
        }
    }
}