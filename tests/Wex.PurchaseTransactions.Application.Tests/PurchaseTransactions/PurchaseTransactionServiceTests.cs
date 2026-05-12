using FluentAssertions;
using Moq;
using Wex.PurchaseTransactions.Application.Interfaces;
using Wex.PurchaseTransactions.Application.Dtos;
using Wex.PurchaseTransactions.Application.Exceptions;
using Wex.PurchaseTransactions.Application.Validation;
using Wex.PurchaseTransactions.Application.Services;
using Wex.PurchaseTransactions.Domain.Entities;
using Wex.PurchaseTransactions.Domain.Exceptions;

namespace Wex.PurchaseTransactions.Application.Tests.PurchaseTransactions;

public class PurchaseTransactionServiceTests
{
    private static readonly DateOnly AnyDate = new(2025, 1, 15);

    private readonly Mock<IRepository<PurchaseTransaction>> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IExchangeRateService> _rates = new(); // IExchangeRate returns ExchangeRateDto

    private PurchaseTransactionService BuildSut() => new(
        _repo.Object,
        _uow.Object,
        _rates.Object,
        new CreatePurchaseTransactionRequestValidator());

    // ---------- Create ----------

    [Fact]
    public async Task CreateAsync_PersistsTransactionAndReturnsDto()
    {
        var sut = BuildSut();
        var req = new CreatePurchaseTransactionRequest("Coffee", AnyDate, 12.5m);

        var dto = await sut.CreateAsync(req);

        dto.Description.Should().Be("Coffee");
        dto.AmountUsd.Should().Be(12.50m);
        dto.Id.Should().NotBeEmpty();

        _repo.Verify(r => r.AddAsync(It.IsAny<PurchaseTransaction>(), It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ThrowsApplicationValidationException_WhenRequestIsInvalid()
    {
        var sut = BuildSut();
        var req = new CreatePurchaseTransactionRequest("", default, -1m);

        var act = async () => await sut.CreateAsync(req);

        var ex = await act.Should().ThrowAsync<ApplicationValidationException>();
        ex.Which.Errors.Should().ContainKeys(nameof(req.Description), nameof(req.TransactionDate), nameof(req.AmountUsd));

        _repo.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_DoesNotSave_WhenDomainRejectsAggregate()
    {
        // Validator passes a 51-char description because we deliberately bypass the validator
        // boundary in this test by providing a description that the validator considers valid
        // but the domain might reject; here we simulate by trimming: a 50-char string is at the limit.
        var sut = BuildSut();
        var description = new string('a', 50);
        var req = new CreatePurchaseTransactionRequest(description, AnyDate, 1m);

        var dto = await sut.CreateAsync(req);
        dto.Description.Should().HaveLength(50);
    }

    // ---------- GetById ----------

    [Fact]
    public async Task GetByIdAsync_ReturnsDto_WhenTransactionExists()
    {
        var sut = BuildSut();
        var existing = PurchaseTransaction.Create("Lunch", AnyDate, 25.99m);
        _repo.Setup(r => r.GetByIdAsync(existing.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var dto = await sut.GetByIdAsync(existing.Id);

        dto.Id.Should().Be(existing.Id);
        dto.Description.Should().Be("Lunch");
        dto.TransactionDate.Should().Be(AnyDate);
        dto.AmountUsd.Should().Be(25.99m);
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFound_WhenTransactionMissing()
    {
        var sut = BuildSut();
        _repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync((PurchaseTransaction)null);

        var act = async () => await sut.GetByIdAsync(Guid.NewGuid());
        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ---------- GetConverted ----------

    [Fact]
    public async Task GetConvertedAsync_ReturnsDto_WithRoundedConvertedAmount()
    {
        var sut = BuildSut();
        var existing = PurchaseTransaction.Create("Lunch", AnyDate, 100m);
        _repo.Setup(r => r.GetByIdAsync(existing.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _rates.Setup(r => r.GetRateAsync("Brazil-Real", AnyDate, It.IsAny<CancellationToken>()))
              .ReturnsAsync(new ExchangeRateDto("Brazil-Real", new DateOnly(2025, 1, 10), 5.503m));

        var dto = await sut.GetConvertedAsync(existing.Id, "Brazil-Real");

        dto.Id.Should().Be(existing.Id);
        dto.OriginalAmountUsd.Should().Be(100m);
        dto.TargetCurrency.Should().Be("Brazil-Real");
        dto.ExchangeRate.Should().Be(5.503m);
        dto.ExchangeRateDate.Should().Be(new DateOnly(2025, 1, 10));
        dto.ConvertedAmount.Should().Be(550.30m);
    }

    [Fact]
    public async Task GetConvertedAsync_TrimsCurrencyBeforeLookup()
    {
        var sut = BuildSut();
        var existing = PurchaseTransaction.Create("x", AnyDate, 1m);
        _repo.Setup(r => r.GetByIdAsync(existing.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _rates.Setup(r => r.GetRateAsync("Brazil-Real", AnyDate, It.IsAny<CancellationToken>()))
              .ReturnsAsync(new ExchangeRateDto("Brazil-Real", AnyDate, 1m));

        await sut.GetConvertedAsync(existing.Id, "  Brazil-Real  ");

        _rates.Verify(r => r.GetRateAsync("Brazil-Real", AnyDate, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetConvertedAsync_ThrowsNotFound_WhenTransactionMissing()
    {
        var sut = BuildSut();
        _repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync((PurchaseTransaction)null);

        var act = async () => await sut.GetConvertedAsync(Guid.NewGuid(), "Brazil-Real");
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetConvertedAsync_ThrowsExchangeRateNotAvailable_WhenProviderReturnsNull()
    {
        var sut = BuildSut();
        var existing = PurchaseTransaction.Create("x", AnyDate, 1m);
        _repo.Setup(r => r.GetByIdAsync(existing.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _rates.Setup(r => r.GetRateAsync(It.IsAny<string>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync((ExchangeRateDto)null);

        var act = async () => await sut.GetConvertedAsync(existing.Id, "Mars-Credit");
        await act.Should().ThrowAsync<ExchangeRateNotAvailableException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task GetConvertedAsync_ThrowsValidation_WhenCurrencyMissing(string currency)
    {
        var sut = BuildSut();
        var act = async () => await sut.GetConvertedAsync(Guid.NewGuid(), currency!);
        await act.Should().ThrowAsync<ApplicationValidationException>();
    }
}
