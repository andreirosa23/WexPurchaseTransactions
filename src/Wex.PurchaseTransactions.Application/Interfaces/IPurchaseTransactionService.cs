using Wex.PurchaseTransactions.Application.Dtos;

namespace Wex.PurchaseTransactions.Application.Interfaces;

public interface IPurchaseTransactionService
{
    Task<PurchaseTransactionDto> CreateAsync(
        CreatePurchaseTransactionRequest request,
        CancellationToken cancellationToken = default);

    Task<PurchaseTransactionDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ConvertedPurchaseTransactionDto> GetConvertedAsync(
        Guid id,
        string targetCurrency,
        CancellationToken cancellationToken = default);
}
