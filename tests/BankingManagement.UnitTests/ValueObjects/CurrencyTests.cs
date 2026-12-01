
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.UnitTests.ValueObjects
{
    public class CurrencyTests
    {
        [Theory]
        [InlineData("INR", 2)]
        [InlineData("USD", 2)]
        [InlineData("EUR", 2)]
        [InlineData("GBP", 2)]
        [InlineData("JPY", 0)]
        [InlineData("KWD", 3)]
        public void FromCode_ShouldReturnCorrectCurrency(
            string code,
            int decimalPlaces)
        {
            // Act
            var currency = Currency.FromCode(code);

            // Assert
            Assert.Equal(code, currency.Code);
            Assert.Equal(decimalPlaces, currency.DecimalPlaces);
        }

        [Fact]
        public void FromCode_ShouldBeCaseInsensitive()
        {
            // Act
            var currency = Currency.FromCode("inr");

            // Assert
            Assert.Equal("INR", currency.Code);
        }

        [Fact]
        public void FromCode_ShouldThrowException_ForUnsupportedCurrency()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(
                () => Currency.FromCode("XYZ"));
        }
    }
}
