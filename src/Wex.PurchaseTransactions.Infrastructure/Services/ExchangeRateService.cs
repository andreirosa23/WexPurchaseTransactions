using System.Globalization;
using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Wex.PurchaseTransactions.Application.Dtos;
using Wex.PurchaseTransactions.Application.Interfaces;
using Wex.PurchaseTransactions.Infrastructure.Dtos;
using Wex.PurchaseTransactions.Infrastructure.Options;

namespace Wex.PurchaseTransactions.Infrastructure.Services;

// DOC: https://fiscaldata.treasury.gov/api-documentation/
public sealed class ExchangeRateService(
    HttpClient httpClient,
    IMemoryCache cache,
    IOptions<TreasuryRatesOfExchangeOptions> options) : IExchangeRateService
{
    private const string Fields = "country_currency_desc,exchange_rate,record_date";
    private readonly TreasuryRatesOfExchangeOptions _options = options.Value;

    public async Task<ExchangeRateDto> GetRateAsync(
        string currency,
        DateOnly purchaseDate,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);

        var cacheKey = $"treasury-rate::{currency}::{purchaseDate:yyyy-MM-dd}";
        if (cache.TryGetValue<ExchangeRateDto>(cacheKey, out var cached))
        {
            return cached;
        }

        var response = await httpClient
            .GetFromJsonAsync<TreasuryRatesResponseDto>(BuildUrl(currency, purchaseDate), cancellationToken);

        var rate = MapRecord(response?.Data.FirstOrDefault());
        if (rate is null)
        {
            return null;
        }

        cache.Set(cacheKey, rate, _options.CacheDuration);
        return rate;
    }

    private string BuildUrl(string currency, DateOnly purchaseDate)
    {
        var windowStart = purchaseDate.AddMonths(-6);
        var filter = $"country_currency_desc:eq:{currency}," +
                     $"record_date:lte:{purchaseDate:yyyy-MM-dd}," +
                     $"record_date:gte:{windowStart:yyyy-MM-dd}";

        return _options.RatesPath
            + $"?fields={Fields}"
            + $"&filter={Uri.EscapeDataString(filter)}"
            + "&sort=-record_date"
            + "&page[number]=1&page[size]=1";
    }

    private static ExchangeRateDto MapRecord(TreasuryRateRecordDto record)
    {
        if (record is null)
        {
            return null;
        }

        if (!decimal.TryParse(record.ExchangeRate, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) || value <= 0m)
        {
            return null;
        }

        if (!DateOnly.TryParse(record.RecordDate, CultureInfo.InvariantCulture, out var date))
        {
            return null;
        }

        return new ExchangeRateDto(record.CountryCurrencyDesc, date, value);
    }
}
