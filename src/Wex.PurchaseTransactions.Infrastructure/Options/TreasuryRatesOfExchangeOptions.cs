namespace Wex.PurchaseTransactions.Infrastructure.Options;

public sealed class TreasuryRatesOfExchangeOptions
{
    public const string SectionName = "Treasury";
    public string BaseUrl { get; init; } = "https://api.fiscaldata.treasury.gov";
    public string RatesPath { get; init; } = "/services/api/fiscal_service/v1/accounting/od/rates_of_exchange";
    public TimeSpan CacheDuration { get; init; } = TimeSpan.FromHours(6);
    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(15);
}
