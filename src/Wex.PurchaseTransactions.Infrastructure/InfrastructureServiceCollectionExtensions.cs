using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wex.PurchaseTransactions.Application.Interfaces;
using Wex.PurchaseTransactions.Infrastructure.Options;
using Wex.PurchaseTransactions.Infrastructure.Services;
using Wex.PurchaseTransactions.Infrastructure.Persistence;

namespace Wex.PurchaseTransactions.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? "Data Source=data/wex.db";

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        services.AddMemoryCache();
        services.AddOptions<TreasuryRatesOfExchangeOptions>()
            .Bind(configuration.GetSection(TreasuryRatesOfExchangeOptions.SectionName));

        services.AddHttpClient<IExchangeRateService, ExchangeRateService>((sp, client) =>
        {
            var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<TreasuryRatesOfExchangeOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = options.RequestTimeout;
            client.DefaultRequestHeaders.Accept.Add(new("application/json"));
        }).AddStandardResilienceHandler();

        return services;
    }
}
