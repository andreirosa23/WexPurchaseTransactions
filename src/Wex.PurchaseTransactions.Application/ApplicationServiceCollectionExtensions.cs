using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Wex.PurchaseTransactions.Application.Interfaces;
using Wex.PurchaseTransactions.Application.Services;
using Wex.PurchaseTransactions.Application.Validation;

namespace Wex.PurchaseTransactions.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreatePurchaseTransactionRequestValidator>();
        services.AddScoped<IPurchaseTransactionService, PurchaseTransactionService>();
        return services;
    }
}
