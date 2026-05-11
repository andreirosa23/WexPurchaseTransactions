using Microsoft.EntityFrameworkCore;
using Wex.PurchaseTransactions.Application.Interfaces;

namespace Wex.PurchaseTransactions.Infrastructure.Persistence;

public sealed class EfRepository<T>(AppDbContext dbContext) : IRepository<T>
    where T : class
{
    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await dbContext.Set<T>().AddAsync(entity, cancellationToken);
    }

    public Task<T> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => dbContext.Set<T>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => EF.Property<Guid>(x, "Id") == id, cancellationToken);
}
