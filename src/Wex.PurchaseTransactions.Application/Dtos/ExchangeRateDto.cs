namespace Wex.PurchaseTransactions.Application.Dtos;

public sealed class ExchangeRateDto(string currency, DateOnly recordDate, decimal rate)
{
    public string Currency { get; init; } = currency;
    public DateOnly RecordDate { get; init; } = recordDate;
    public decimal Rate { get; init; } = rate;
}
