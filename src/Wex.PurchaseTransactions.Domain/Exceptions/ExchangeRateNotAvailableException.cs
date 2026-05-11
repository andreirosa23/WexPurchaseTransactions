namespace Wex.PurchaseTransactions.Domain.Exceptions;

public sealed class ExchangeRateNotAvailableException (string currency) : DomainException($"The purchase cannot be converted to '{currency}'") {}
