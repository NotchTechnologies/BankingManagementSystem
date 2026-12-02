using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.UnitTests.ValueObjects
{
    public class PhoneNumberTests
{
    [Theory]
    [InlineData("+919876543210")]
    [InlineData("+12025550123")]
    [InlineData("+442079460958")]
    public void From_ShouldCreatePhoneNumber_WhenValid(string value)
    {
        var phone = PhoneNumber.From(value);

        Assert.Equal(value, phone.Value);
    }

    [Fact]
    public void From_ShouldNormalizePhoneNumber()
    {
        var phone = PhoneNumber.From("+91 98765 43210");

        Assert.Equal("+919876543210", phone.Value);
    }

    [Fact]
    public void From_ShouldNormalizePhoneNumber_WithParenthesesAndHyphens()
    {
        var phone = PhoneNumber.From("+91 (98765)-43210");

        Assert.Equal("+919876543210", phone.Value);
    }

    [Theory]
    [InlineData("9876543210")]
    [InlineData("0912345678")]
    [InlineData("+0123456789")]
    [InlineData("+9198765432101234")]
    [InlineData("+91ABC543210")]
    [InlineData("++919876543210")]
    [InlineData("")]
    [InlineData("   ")]
    public void From_ShouldThrowException_WhenInvalid(string value)
    {
        Assert.Throws<ArgumentException>(
            () => PhoneNumber.From(value));
    }

    [Fact]
    public void From_ShouldThrowException_WhenNull()
    {
        Assert.Throws<ArgumentNullException>(
            () => PhoneNumber.From(null!));
    }

    [Fact]
    public void PhoneNumbers_ShouldBeEqual_WhenNormalizedValuesAreSame()
    {
        var first = PhoneNumber.From("+919876543210");
        var second = PhoneNumber.From("+91 98765 43210");

        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void PhoneNumbers_ShouldNotBeEqual_WhenValuesAreDifferent()
    {
        var first = PhoneNumber.From("+919876543210");
        var second = PhoneNumber.From("+919876543211");

        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }

    [Fact]
    public void ToString_ShouldReturnNormalizedPhoneNumber()
    {
        var phone = PhoneNumber.From("+91 98765 43210");

        Assert.Equal("+919876543210", phone.ToString());
    }
}
}