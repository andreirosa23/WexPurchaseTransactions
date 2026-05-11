using System.Text.Json.Serialization;

namespace Wex.PurchaseTransactions.Infrastructure.Dtos;

internal sealed class TreasuryRateRecordDto
{
    [JsonPropertyName("country_currency_desc")]
    public string CountryCurrencyDesc { get; set; }

    [JsonPropertyName("exchange_rate")]
    public string ExchangeRate { get; set; }

    [JsonPropertyName("record_date")]
    public string RecordDate { get; set; }
}

internal sealed class TreasuryRatesResponseDto
{
    [JsonPropertyName("data")]
    public List<TreasuryRateRecordDto> Data { get; set; } = [];
}
