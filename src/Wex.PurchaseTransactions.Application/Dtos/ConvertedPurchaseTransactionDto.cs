namespace Wex.PurchaseTransactions.Application.Dtos;

public sealed class ConvertedPurchaseTransactionDto(
    Guid id,
    string description,
    DateOnly transactionDate,
    decimal originalAmountUsd,
    string targetCurrency,
    DateOnly exchangeRateDate,
    decimal exchangeRate,
    decimal convertedAmount)
{
    public Guid Id { get; init; } = id;
    public string Description { get; init; } = description;
    public DateOnly TransactionDate { get; init; } = transactionDate;
    public decimal OriginalAmountUsd { get; init; } = originalAmountUsd;
    public string TargetCurrency { get; init; } = targetCurrency;
    public DateOnly ExchangeRateDate { get; init; } = exchangeRateDate;
    public decimal ExchangeRate { get; init; } = exchangeRate;
    public decimal ConvertedAmount { get; init; } = convertedAmount;
}
