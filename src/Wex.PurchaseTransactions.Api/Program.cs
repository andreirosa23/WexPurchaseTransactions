using Wex.PurchaseTransactions.Api.Middlewares;
using Wex.PurchaseTransactions.Application;
using Wex.PurchaseTransactions.Infrastructure;
using Wex.PurchaseTransactions.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "data"));

// Andrei's comment:
// Apply EF migrations and create the SQLite database on startup
// In a real prod app, it'd be removed out of here and would go to the deploy pipeline 
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapControllers();

app.Run();
