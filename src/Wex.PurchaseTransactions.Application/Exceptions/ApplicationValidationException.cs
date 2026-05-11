namespace Wex.PurchaseTransactions.Application.Exceptions;

public sealed class ApplicationValidationException
    (IReadOnlyDictionary<string, string[]> errors) : Exception("One or more validation errors occurred.")
{
    public ApplicationValidationException(string field, string error)
        : this(new Dictionary<string, string[]> { [field] = [error] })
    {
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
