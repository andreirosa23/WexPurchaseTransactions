using Wex.PurchaseTransactions.Application.Dtos;

namespace Wex.PurchaseTransactions.Application.Interfaces;

public interface IExchangeRate
{
    Task<ExchangeRateDto> GetRateAsync(
        string currency,
        DateOnly purchaseDate,
        CancellationToken cancellationToken = default);
}
