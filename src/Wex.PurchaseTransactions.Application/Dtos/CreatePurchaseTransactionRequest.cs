namespace Wex.PurchaseTransactions.Application.Dtos;

public sealed class CreatePurchaseTransactionRequest(string description, DateOnly transactionDate, decimal amountUsd)
{
    public string Description { get; init; } = description;
    public DateOnly TransactionDate { get; init; } = transactionDate;
    public decimal AmountUsd { get; init; } = amountUsd;
}
