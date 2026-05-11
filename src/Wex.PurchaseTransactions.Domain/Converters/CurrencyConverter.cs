using Wex.PurchaseTransactions.Domain.Entities;

namespace Wex.PurchaseTransactions.Domain.Converters;

public static class CurrencyConverter
{
    public static decimal Convert(PurchaseTransaction transaction, decimal exchangeRate)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        if (exchangeRate <= 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(exchangeRate), exchangeRate, "Exchange rate must be positive.");
        }

        var converted = transaction.AmountUsd * exchangeRate;
        return Math.Round(converted, 2, MidpointRounding.ToEven);
    }
}
