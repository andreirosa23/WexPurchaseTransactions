using FluentAssertions;
using Wex.PurchaseTransactions.Application.Dtos;
using Wex.PurchaseTransactions.Application.Validation;

namespace Wex.PurchaseTransactions.Application.Tests.PurchaseTransactions;

public class CreatePurchaseTransactionRequestValidatorTests
{
    private readonly CreatePurchaseTransactionRequestValidator _sut = new();

    [Fact]
    public void Valid_Request_Passes()
    {
        var req = new CreatePurchaseTransactionRequest("Coffee", new DateOnly(2025, 1, 1), 1.99m);
        _sut.Validate(req).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Description_TooLong_Fails()
    {
        var req = new CreatePurchaseTransactionRequest(new string('a', 51), new DateOnly(2025, 1, 1), 1m);
        _sut.Validate(req).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Amount_NotPositive_Fails()
    {
        var req = new CreatePurchaseTransactionRequest("x", new DateOnly(2025, 1, 1), 0m);
        _sut.Validate(req).IsValid.Should().BeFalse();
    }

    [Fact]
    public void TransactionDate_Default_Fails()
    {
        var req = new CreatePurchaseTransactionRequest("x", default, 1m);
        _sut.Validate(req).IsValid.Should().BeFalse();
    }

    [Fact]
    public void TransactionDate_Future_Fails()
    {
        var req = new CreatePurchaseTransactionRequest("x", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), 1m);
        _sut.Validate(req).IsValid.Should().BeFalse();
    }
}
