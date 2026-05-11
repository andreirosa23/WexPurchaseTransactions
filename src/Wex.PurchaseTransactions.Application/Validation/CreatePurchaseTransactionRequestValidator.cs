using FluentValidation;
using Wex.PurchaseTransactions.Application.Dtos;
using Wex.PurchaseTransactions.Domain.Entities;

namespace Wex.PurchaseTransactions.Application.Validation;

public sealed class CreatePurchaseTransactionRequestValidator
    : AbstractValidator<CreatePurchaseTransactionRequest>
{
    public CreatePurchaseTransactionRequestValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(PurchaseTransaction.MaxDescriptionLength)
            .WithMessage($"Description must not exceed {PurchaseTransaction.MaxDescriptionLength} characters.");

        RuleFor(x => x.TransactionDate)
            .NotEqual(default(DateOnly)).WithMessage("Transaction date is required.")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("Transaction date cannot be in the future.");

        RuleFor(x => x.AmountUsd)
            .GreaterThan(0m).WithMessage("Purchase amount must be a positive value.");
    }
}
