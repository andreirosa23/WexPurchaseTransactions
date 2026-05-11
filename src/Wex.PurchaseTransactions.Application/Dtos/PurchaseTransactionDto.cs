namespace Wex.PurchaseTransactions.Application.Dtos;

public sealed class PurchaseTransactionDto(Guid id, string description, DateOnly transactionDate, decimal amountUsd)
{
    public Guid Id { get; init; } = id;
    public string Description { get; init; } = description;
    public DateOnly TransactionDate { get; init; } = transactionDate;
    public decimal AmountUsd { get; init; } = amountUsd;
}
