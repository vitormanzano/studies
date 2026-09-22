using ValueObjects.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace ValueObjects.Tests.ValueObjects;

public class MoneyTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(10.20)]
    [InlineData(100)]
    public void Create_ValidValue_ShouldCreateAnInstance(decimal value)
    {
        var money = Money.Create(value);

        money.Should().NotBeNull();
        money.Amount.Should().Be(value);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(0)]
    public void Create_InvalidValue_ThrowsArgumentException(decimal value)
    {
        Action act = () => Money.Create(value);

        act.Should().Throw<ArgumentException>()
           .WithMessage("*greater than zero*");
    }

    [Fact]
    public void Add_ValidAmount_ShouldCreateANewInstanceWithTheAddedAmount()
    {
        var money = Money.Create(100);

        var newMoney = money.Add(200);

        newMoney.Should().NotBeNull();
        newMoney.Amount.Should().Be(300);
        money.Amount.Should().Be(100);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Add_InvalidAmount_ThrowsArgumentException(decimal invalidAmount)
    {
        var money = Money.Create(100);

        Action act = () => money.Add(invalidAmount);

        act.Should().Throw<ArgumentException>()
           .WithMessage("*must be greater than zero*");
    }

    [Theory]
    [InlineData("USD", 5.0, 20)]
    [InlineData("ARS", 0.01, 10000)]
    public void Convert_ToSupportedCurrency_ShouldReturnConvertedValue(string targetCurrency, decimal exchangeRate, decimal expectedAmount)
    {
        var money = Money.Create(100);

        var convertedAmount = money.Convert(targetCurrency, exchangeRate);

        convertedAmount.Should().Be(expectedAmount);
    }

    [Fact]
    public void Convert_ToUnsupportedCurrency_ThrowsArgumentException()
    {
        var money = Money.Create(100);

        Action act = () => money.Convert("EUR", 6.0m);

        act.Should().Throw<ArgumentException>()
           .WithMessage("*Unsupported currency*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Convert_InvalidExchangeRate_ThrowsArgumentException(decimal invalidRate)
    {
        var money = Money.Create(100);

        Action act = () => money.Convert("USD", invalidRate);

        act.Should().Throw<ArgumentException>()
           .WithMessage("*ExchangeRate must be greater than zero*");
    }
}
