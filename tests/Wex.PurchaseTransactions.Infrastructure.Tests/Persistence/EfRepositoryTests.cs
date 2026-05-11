using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wex.PurchaseTransactions.Domain.Entities;
using Wex.PurchaseTransactions.Infrastructure.Persistence;

namespace Wex.PurchaseTransactions.Infrastructure.Tests.Persistence;

public class EfRepositoryTests : IAsyncLifetime
{
    private Microsoft.Data.Sqlite.SqliteConnection _connection = null!;

    public async Task InitializeAsync()
    {
        _connection = new Microsoft.Data.Sqlite.SqliteConnection("DataSource=:memory:");
        await _connection.OpenAsync();
    }

    public async Task DisposeAsync() => await _connection.DisposeAsync();

    private AppDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;
        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task AddAsync_PersistsTransaction_AndGetByIdReturnsIt()
    {
        var transaction = PurchaseTransaction.Create("Coffee", new DateOnly(2025, 1, 15), 12.50m);

        await using (var context = NewContext())
        {
            var repo = new EfRepository<PurchaseTransaction>(context);
            await repo.AddAsync(transaction);
            await context.SaveChangesAsync();
        }

        await using (var context = NewContext())
        {
            var repo = new EfRepository<PurchaseTransaction>(context);
            var fetched = await repo.GetByIdAsync(transaction.Id);
            fetched.Should().NotBeNull();
            fetched!.Description.Should().Be("Coffee");
            fetched.AmountUsd.Should().Be(12.50m);
            fetched.TransactionDate.Should().Be(new DateOnly(2025, 1, 15));
        }
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenMissing()
    {
        await using var context = NewContext();
        var repo = new EfRepository<PurchaseTransaction>(context);
        (await repo.GetByIdAsync(Guid.NewGuid())).Should().BeNull();
    }
}
