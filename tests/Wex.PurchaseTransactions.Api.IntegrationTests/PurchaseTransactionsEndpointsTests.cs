using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Wex.PurchaseTransactions.Application.Dtos;

namespace Wex.PurchaseTransactions.Api.IntegrationTests;

public class PurchaseTransactionsEndpointsTests : IClassFixture<WexApiFactory>
{
    private readonly WexApiFactory _factory;

    public PurchaseTransactionsEndpointsTests(WexApiFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
        _factory.ExchangeRates.Reset();
    }

    [Fact]
    public async Task Post_Then_GetConverted_ReturnsConvertedAmount()
    {
        var client = _factory.CreateClient();
        var purchaseDate = new DateOnly(2025, 1, 15);

        _factory.ExchangeRates.SetRate("Brazil-Real",
            new ExchangeRateDto("Brazil-Real", new DateOnly(2025, 1, 10), 5.503m));

        var create = await client.PostAsJsonAsync("/api/purchase-transactions",
            new CreatePurchaseTransactionRequest("Coffee", purchaseDate, 100m));
        create.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await create.Content.ReadFromJsonAsync<PurchaseTransactionDto>();
        created.Should().NotBeNull();

        var get = await client.GetAsync($"/api/purchase-transactions/{created!.Id}/converted?currency=Brazil-Real");
        get.StatusCode.Should().Be(HttpStatusCode.OK);
        var converted = await get.Content.ReadFromJsonAsync<ConvertedPurchaseTransactionDto>();

        converted.Should().NotBeNull();
        converted!.OriginalAmountUsd.Should().Be(100m);
        converted.ExchangeRate.Should().Be(5.503m);
        converted.ConvertedAmount.Should().Be(550.30m);
        converted.TargetCurrency.Should().Be("Brazil-Real");
        converted.ExchangeRateDate.Should().Be(new DateOnly(2025, 1, 10));
    }

    [Fact]
    public async Task Post_ReturnsBadRequest_WhenValidationFails()
    {
        var client = _factory.CreateClient();
        var resp = await client.PostAsJsonAsync("/api/purchase-transactions",
            new CreatePurchaseTransactionRequest("", default, -1m));
        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetConverted_ReturnsNotFound_WhenIdUnknown()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync($"/api/purchase-transactions/{Guid.NewGuid()}/converted?currency=Brazil-Real");
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetConverted_Returns422_WhenNoRateAvailable()
    {
        var client = _factory.CreateClient();

        var create = await client.PostAsJsonAsync("/api/purchase-transactions",
            new CreatePurchaseTransactionRequest("x", new DateOnly(2025, 1, 15), 1m));
        var dto = await create.Content.ReadFromJsonAsync<PurchaseTransactionDto>();

        var get = await client.GetAsync($"/api/purchase-transactions/{dto!.Id}/converted?currency=Mars-Credit");
        get.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

}
