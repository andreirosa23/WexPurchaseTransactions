using System.Net;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Moq.Protected;
using Wex.PurchaseTransactions.Infrastructure.Options;
using Wex.PurchaseTransactions.Infrastructure.Services;

namespace Wex.PurchaseTransactions.Infrastructure.Tests.ExchangeRates;

public class TreasuryExchangeRateServiceTests
{
    private static readonly Uri BaseUri = new("https://api.example.test");

    private static (ExchangeRateService Sut, Mock<HttpMessageHandler> Handler) BuildSut(string responseJson, HttpStatusCode status = HttpStatusCode.OK)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(status)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            });

        var http = new HttpClient(handler.Object) { BaseAddress = BaseUri };
        var cache = new MemoryCache(new MemoryCacheOptions());
        var options = Microsoft.Extensions.Options.Options.Create(new TreasuryRatesOfExchangeOptions
        {
            BaseUrl = BaseUri.ToString(),
            CacheDuration = TimeSpan.FromMinutes(1),
        });

        var sut = new ExchangeRateService(http, cache, options);
        return (sut, handler);
    }

    [Fact]
    public async Task GetRateAsync_ReturnsParsedRate_FromTreasuryResponse()
    {
        const string body = """
            { "data": [ { "country_currency_desc": "Brazil-Real", "exchange_rate": "5.503", "record_date": "2025-01-10" } ] }
            """;
        var (sut, _) = BuildSut(body);

        var rate = await sut.GetRateAsync("Brazil-Real", new DateOnly(2025, 1, 15));

        rate.Should().NotBeNull();
        rate.Currency.Should().Be("Brazil-Real");
        rate.RecordDate.Should().Be(new DateOnly(2025, 1, 10));
        rate.Rate.Should().Be(5.503m);
    }

    [Fact]
    public async Task GetRateAsync_ReturnsNull_WhenDataIsEmpty()
    {
        var (sut, _) = BuildSut("""{ "data": [] }""");
        var rate = await sut.GetRateAsync("Mars-Credit", new DateOnly(2025, 1, 15));
        rate.Should().BeNull();
    }

    [Fact]
    public async Task GetRateAsync_BuildsFilterWith6MonthLookbackAndPurchaseDate()
    {
        const string body = """{ "data": [ { "country_currency_desc": "Brazil-Real", "exchange_rate": "5.0", "record_date": "2025-01-10" } ] }""";
        var (sut, handler) = BuildSut(body);

        await sut.GetRateAsync("Brazil-Real", new DateOnly(2025, 1, 15));

        handler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(m =>
                m.RequestUri!.PathAndQuery.Contains("record_date%3Alte%3A2025-01-15", StringComparison.Ordinal) &&
                m.RequestUri.PathAndQuery.Contains("record_date%3Agte%3A2024-07-15", StringComparison.Ordinal) &&
                m.RequestUri.PathAndQuery.Contains("country_currency_desc%3Aeq%3ABrazil-Real", StringComparison.Ordinal) &&
                m.RequestUri.PathAndQuery.Contains("sort=-record_date", StringComparison.Ordinal)),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GetRateAsync_CachesSuccessfulLookup_AndDoesNotCallHttpAgain()
    {
        const string body = """{ "data": [ { "country_currency_desc": "Brazil-Real", "exchange_rate": "5.0", "record_date": "2025-01-10" } ] }""";
        var (sut, handler) = BuildSut(body);

        await sut.GetRateAsync("Brazil-Real", new DateOnly(2025, 1, 15));
        await sut.GetRateAsync("Brazil-Real", new DateOnly(2025, 1, 15));

        handler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GetRateAsync_ReturnsNull_WhenRateIsUnparseable()
    {
        const string body = """{ "data": [ { "country_currency_desc": "Brazil-Real", "exchange_rate": "abc", "record_date": "2025-01-10" } ] }""";
        var (sut, _) = BuildSut(body);

        (await sut.GetRateAsync("Brazil-Real", new DateOnly(2025, 1, 15))).Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task GetRateAsync_ThrowsArgumentException_WhenCurrencyMissing(string currency)
    {
        var (sut, _) = BuildSut("""{ "data": [] }""");
        var act = async () => await sut.GetRateAsync(currency!, new DateOnly(2025, 1, 15));
        await act.Should().ThrowAsync<ArgumentException>();
    }
}
