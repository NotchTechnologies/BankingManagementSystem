using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.UnitTests.ValueObjects
{
    public class MoneyTests
    {
        [Fact]
    public void Create_ShouldCreateMoney_WhenValidAmountProvided()
    {
        // Act
        var money = Money.Create(1000m, Currency.INR);

        // Assert
        Assert.Equal(1000m, money.Amount);
        Assert.Equal(Currency.INR, money.Currency);
    }

    [Fact]
    public void Add_ShouldReturnCorrectAmount_WhenCurrenciesMatch()
    {
        // Arrange
        var first = Money.Create(100m, Currency.INR);
        var second = Money.Create(200m, Currency.INR);

        // Act
        var result = first.Add(second);

        // Assert
        Assert.Equal(300m, result.Amount);
        Assert.Equal(Currency.INR, result.Currency);
    }

    [Fact]
    public void Subtract_ShouldReturnCorrectAmount_WhenCurrenciesMatch()
    {
        // Arrange
        var first = Money.Create(300m, Currency.INR);
        var second = Money.Create(100m, Currency.INR);

        // Act
        var result = first.Subtract(second);

        // Assert
        Assert.Equal(200m, result.Amount);
    }

    [Fact]
    public void Add_ShouldThrowException_WhenCurrenciesDiffer()
    {
        // Arrange
        var inr = Money.Create(100m, Currency.INR);
        var usd = Money.Create(100m, Currency.USD);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => inr.Add(usd));
    }

    [Fact]
    public void Create_ShouldThrowException_WhenPrecisionExceedsCurrencyLimit()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => Money.Create(100.123m, Currency.INR));
    }

    [Fact]
    public void Create_ShouldAcceptZeroDecimalPlaces_ForJPY()
    {
        // Act
        var money = Money.Create(100m, Currency.JPY);

        // Assert
        Assert.Equal(100m, money.Amount);
    }

    [Fact]
    public void Create_ShouldAcceptThreeDecimalPlaces_ForKWD()
    {
        // Act
        var money = Money.Create(100.125m, Currency.KWD);

        // Assert
        Assert.Equal(100.125m, money.Amount);
    }

    [Fact]
    public void Money_ShouldBeEqual_WhenAmountAndCurrencyMatch()
    {
        // Arrange
        var first = Money.Create(100m, Currency.INR);
        var second = Money.Create(100m, Currency.INR);

        // Assert
        Assert.Equal(first, second);
    }

    [Fact]
    public void Zero_ShouldReturnZeroMoney()
    {
        // Act
        var money = Money.Zero(Currency.INR);

        // Assert
        Assert.Equal(0m, money.Amount);
    }

    [Fact]
    public void AddOperator_ShouldWorkCorrectly()
    {
        // Arrange
        var first = Money.Create(100m, Currency.INR);
        var second = Money.Create(200m, Currency.INR);

        // Act
        var result = first + second;

        // Assert
        Assert.Equal(300m, result.Amount);
    }
    }
}