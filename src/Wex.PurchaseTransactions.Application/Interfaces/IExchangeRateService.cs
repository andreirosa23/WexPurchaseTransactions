using Wex.PurchaseTransactions.Application.Dtos;

namespace Wex.PurchaseTransactions.Application.Interfaces;

public interface IExchangeRateService
{
    Task<ExchangeRateDto> GetRateAsync(
        string currency,
        DateOnly purchaseDate,
        CancellationToken cancellationToken = default);
}
