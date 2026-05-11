using FluentAssertions;
using Wex.PurchaseTransactions.Domain.Entities;
using Wex.PurchaseTransactions.Domain.Converters;

namespace Wex.PurchaseTransactions.Domain.Tests.Services;

public class CurrencyConverterTests
{
    private static PurchaseTransaction NewTx(decimal usd)
        => PurchaseTransaction.Create("x", new DateOnly(2025, 1, 15), usd);

    [Theory]
    [InlineData(100.00, 5.503, 550.30)]
    [InlineData(10.00, 0.85, 8.50)]
    [InlineData(0.01, 1.0, 0.01)]
    public void Convert_MultipliesAndRoundsToTwoDecimals(decimal usd, decimal rate, decimal expected)
    {
        CurrencyConverter.Convert(NewTx(usd), rate).Should().Be(expected);
    }

    [Fact]
    public void Convert_UsesBankersRoundingAtTheCent()
    {
        CurrencyConverter.Convert(NewTx(1m), 1.005m).Should().Be(1.00m);
        CurrencyConverter.Convert(NewTx(1m), 1.015m).Should().Be(1.02m);
    }

    [Fact]
    public void Convert_ThrowsWhenRateIsNotPositive()
    {
        Action act = () => CurrencyConverter.Convert(NewTx(1m), 0m);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Convert_ThrowsWhenTransactionIsNull()
    {
        Action act = () => CurrencyConverter.Convert(null!, 1m);
        act.Should().Throw<ArgumentNullException>();
    }
}
