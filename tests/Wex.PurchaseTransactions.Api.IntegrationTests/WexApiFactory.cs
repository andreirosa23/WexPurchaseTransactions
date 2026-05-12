using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Wex.PurchaseTransactions.Application.Interfaces;
using Wex.PurchaseTransactions.Application.Dtos;
using Wex.PurchaseTransactions.Infrastructure.Persistence;

namespace Wex.PurchaseTransactions.Api.IntegrationTests;

public sealed class WexApiFactory : WebApplicationFactory<Program>
{
    private readonly Microsoft.Data.Sqlite.SqliteConnection _connection;
    public StubExchangeRateProvider ExchangeRates { get; } = new();

    public WexApiFactory()
    {
        _connection = new Microsoft.Data.Sqlite.SqliteConnection("DataSource=:memory:");
        _connection.Open();
    }

    public void ResetDatabase()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(o => o.UseSqlite(_connection));

            services.RemoveAll<IExchangeRateService>();
            services.AddSingleton<IExchangeRateService>(ExchangeRates);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}

public sealed class StubExchangeRateProvider : IExchangeRateService
{
    private readonly Dictionary<string, ExchangeRateDto> _rates = new(StringComparer.OrdinalIgnoreCase);

    public void SetRate(string currency, ExchangeRateDto rate) => _rates[currency] = rate;
    public void Reset() => _rates.Clear();

    public Task<ExchangeRateDto> GetRateAsync(string currency, DateOnly purchaseDate, CancellationToken cancellationToken = default)
        => Task.FromResult(_rates.TryGetValue(currency, out var r) ? r : null);
}
