using FluentValidation;
using Wex.PurchaseTransactions.Application.Dtos;
using Wex.PurchaseTransactions.Application.Exceptions;
using Wex.PurchaseTransactions.Application.Interfaces;
using Wex.PurchaseTransactions.Domain.Converters;
using Wex.PurchaseTransactions.Domain.Entities;
using Wex.PurchaseTransactions.Domain.Exceptions;

namespace Wex.PurchaseTransactions.Application.Services;

public sealed class PurchaseTransactionService(
    IRepository<PurchaseTransaction> purchaseTransactionRepository,
    IUnitOfWork unitOfWork,
    IExchangeRateService exchangeRateService,
    IValidator<CreatePurchaseTransactionRequest> createValidator)
    : IPurchaseTransactionService
{
    public async Task<PurchaseTransactionDto> CreateAsync(
        CreatePurchaseTransactionRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validation = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            throw new ApplicationValidationException(errors);
        }

        var transaction = PurchaseTransaction.Create(
            request.Description,
            request.TransactionDate,
            request.AmountUsd);

        await purchaseTransactionRepository.AddAsync(transaction, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new(transaction.Id, transaction.Description, transaction.TransactionDate, transaction.AmountUsd);
    }

    public async Task<PurchaseTransactionDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var transaction = await purchaseTransactionRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(PurchaseTransaction), id);

        return new(transaction.Id, transaction.Description, transaction.TransactionDate, transaction.AmountUsd);
    }

    public async Task<ConvertedPurchaseTransactionDto> GetConvertedAsync(
        Guid id,
        string targetCurrency,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(targetCurrency))
        {
            throw new ApplicationValidationException(nameof(targetCurrency), "Target currency is required.");
        }

        var transaction = await purchaseTransactionRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(PurchaseTransaction), id);

        var rate = await exchangeRateService.GetRateAsync(targetCurrency.Trim(), transaction.TransactionDate, cancellationToken)
            ?? throw new ExchangeRateNotAvailableException(targetCurrency);

        var converted = CurrencyConverter.Convert(transaction, rate.Rate);

        return new(
            transaction.Id,
            transaction.Description,
            transaction.TransactionDate,
            transaction.AmountUsd,
            rate.Currency,
            rate.RecordDate,
            rate.Rate,
            converted);
    }
}
