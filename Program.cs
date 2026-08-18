using BudgetTracker.Contracts;
using BudgetTracker.Data;
using BudgetTracker.Model;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

app.MapGet("/status", async (AppDbContext db) =>
{
    var monthlyBudget = await db.MonthlyBudgets.SingleOrDefaultAsync(
        b => b.Year == DateTime.Today.Year &&
        b.Month == DateTime.Today.Month
    );

    if (monthlyBudget == null)
        return Results.NotFound(new
        {
            error = "Monthly budget not found."
        });

    decimal luxurySpent = await db.Transactions.Where(t => t.MonthlyBudgetId == monthlyBudget.Id && t.Type == TransactionType.Luxury).SumAsync(t => t.Amount);
    decimal necessitiesSpent = await db.Transactions.Where(t => t.MonthlyBudgetId == monthlyBudget.Id && t.Type == TransactionType.Necessity).SumAsync(t => t.Amount);

    return Results.Ok(new StatusResponse()
    {
        LuxuryRemaining = monthlyBudget.LuxuryAllowance + monthlyBudget.LuxuryRollover - luxurySpent,
        NecessityRemaining = monthlyBudget.NecessitiesAllowance + monthlyBudget.NecessitiesRollover - necessitiesSpent
    });
});

app.MapGet("/transactions", () =>
{
    return "Transactions history";
});

app.MapPost("/transactions", async (CreateTransactionRequest transactionRequest, AppDbContext db) =>
{
    var monthlyBudget = await db.MonthlyBudgets.SingleOrDefaultAsync(
        b => b.Year == DateTime.Today.Year &&
        b.Month == DateTime.Today.Month
    );

    if (monthlyBudget == null) return Results.Conflict(new
    {
        error = "Current monthly budget has not been initialized."
    });

    Transaction transaction = new()
    {
        Amount = transactionRequest.Amount,
        Description = transactionRequest.Description,
        Type = transactionRequest.Type,
        MonthlyBudget = monthlyBudget,
        CreatedAt = DateTimeOffset.UtcNow
    };

    db.Transactions.Add(transaction);

    await db.SaveChangesAsync();

    TransactionResponse response = new()
    {
        Id = transaction.Id,
        Amount = transaction.Amount,
        Description = transaction.Description,
        Type = transaction.Type,
        CreatedAt = transaction.CreatedAt
    };

    return Results.Ok(response);
});

app.MapPost("/monthly-budget", async (AppDbContext db) =>
{
    // TODO:
});

app.Run();

async Task<MonthlyBudget> CreateCurrentMonthlyBudgetAsync(AppDbContext db)
{
    var monthlyBudget = await db.MonthlyBudgets.SingleOrDefaultAsync(
        b => b.Year == DateTime.Today.Year &&
        b.Month == DateTime.Today.Month
    );

    decimal netSalary = builder.Configuration.GetValue<decimal>("Budget:NetSalary");
    decimal luxuriesPercentage = builder.Configuration.GetValue<decimal>("Budget:LuxuriesPercentage");
    decimal necessitiesPercentage = builder.Configuration.GetValue<decimal>("Budget:NecessitiesPercentage");

    monthlyBudget = new()
    {
        Year = DateTime.Today.Year,
        Month = DateTime.Today.Month,
        LuxuryRollover = 0,
        NecessitiesRollover = 0,
        NetSalary = netSalary,
        LuxuryAllowance = netSalary * luxuriesPercentage,
        NecessitiesAllowance = netSalary * necessitiesPercentage,
    };

    db.MonthlyBudgets.Add(monthlyBudget);

    await db.SaveChangesAsync();

    return monthlyBudget;
}