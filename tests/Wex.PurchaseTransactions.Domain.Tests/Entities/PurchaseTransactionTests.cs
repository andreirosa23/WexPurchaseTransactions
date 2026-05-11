using FluentAssertions;
using Wex.PurchaseTransactions.Domain.Entities;
using Wex.PurchaseTransactions.Domain.Exceptions;

namespace Wex.PurchaseTransactions.Domain.Tests.Entities;

public class PurchaseTransactionTests
{
    private static readonly DateOnly AnyDate = new(2025, 1, 15);

    [Fact]
    public void Create_AssignsNewIdAndStoresFields()
    {
        var t = PurchaseTransaction.Create("Coffee", AnyDate, 12.50m);

        t.Id.Should().NotBeEmpty();
        t.Description.Should().Be("Coffee");
        t.TransactionDate.Should().Be(AnyDate);
        t.AmountUsd.Should().Be(12.50m);
    }

    [Fact]
    public void Create_TrimsDescription()
    {
        var t = PurchaseTransaction.Create("  Lunch  ", AnyDate, 1m);
        t.Description.Should().Be("Lunch");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_RejectsEmptyDescription(string description)
    {
        Action act = () => PurchaseTransaction.Create(description!, AnyDate, 1m);
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*required*");
    }

    [Fact]
    public void Create_RejectsDescriptionLongerThan50Characters()
    {
        var longDescription = new string('a', 51);
        Action act = () => PurchaseTransaction.Create(longDescription, AnyDate, 1m);
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*50 characters*");
    }

    [Fact]
    public void Create_AcceptsDescriptionExactlyAtLimit()
    {
        var description = new string('a', 50);
        var t = PurchaseTransaction.Create(description, AnyDate, 1m);
        t.Description.Should().HaveLength(50);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-0.01)]
    [InlineData(-100)]
    public void Create_RejectsNonPositiveAmount(decimal amount)
    {
        Action act = () => PurchaseTransaction.Create("x", AnyDate, amount);
        act.Should().Throw<DomainValidationException>()
            .WithMessage("*positive*");
    }

    [Theory]
    [InlineData(1.005, 1.00)] 
    [InlineData(1.015, 1.02)]
    [InlineData(1.234, 1.23)]
    [InlineData(1.235, 1.24)]
    public void Create_RoundsAmountToCent_UsingBankersRounding(decimal input, decimal expected)
    {
        var t = PurchaseTransaction.Create("x", AnyDate, input);
        t.AmountUsd.Should().Be(expected);
    }
}
