using Wex.PurchaseTransactions.Domain.Exceptions;

namespace Wex.PurchaseTransactions.Domain.Entities;

public sealed class PurchaseTransaction
{
    public const int MaxDescriptionLength = 50;

    public Guid Id { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DateOnly TransactionDate { get; private set; }
    public decimal AmountUsd { get; private set; }

    private PurchaseTransaction() { }

    private PurchaseTransaction(Guid id, string description, DateOnly transactionDate, decimal amountUsd)
    {
        Id = id;
        Description = description;
        TransactionDate = transactionDate;
        AmountUsd = amountUsd;
    }

    public static PurchaseTransaction Create(string description, DateOnly transactionDate, decimal amountUsd)
    {
        ValidateDescription(description);
        ValidateAmount(amountUsd);

        var rounded = Math.Round(amountUsd, 2, MidpointRounding.ToEven);
        return new PurchaseTransaction(Guid.NewGuid(), description.Trim(), transactionDate, rounded);
    }

    private static void ValidateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainValidationException("Description is required.");
        }

        if (description.Length > MaxDescriptionLength)
        {
            throw new DomainValidationException(
                $"Description must not exceed {MaxDescriptionLength} characters.");
        }
    }

    private static void ValidateAmount(decimal amountUsd)
    {
        if (amountUsd <= 0m)
        {
            throw new DomainValidationException("Purchase amount must be a positive value.");
        }
    }
}
