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
    var monthlyBudget = await GetCurrentMonthlyBudgetAsync(db);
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

app.MapGet("/transactions", async (AppDbContext db) =>
{
    var monthlyBudget = await GetCurrentMonthlyBudgetAsync(db);
    if (monthlyBudget == null) return Results.NotFound(new
    {
        error = "Monthly budget has not been initialized."
    });

    var monthlyTransactions = await db.Transactions
    .Where(t => t.MonthlyBudgetId == monthlyBudget.Id)
    .Select(t => new TransactionResponse()
    {
        Id = t.Id,
        CreatedAt = t.CreatedAt,
        Type = t.Type,
        Amount = t.Amount,
        Description = t.Description
    })
    .ToListAsync();

    var sortedMonthlyTransactions = monthlyTransactions.OrderByDescending(t => t.CreatedAt).ToList();

    return Results.Ok(new MonthlyTransactionsResponse()
    {
        Transactions = sortedMonthlyTransactions
    });
});

app.MapPost("/transactions", async (CreateTransactionRequest transactionRequest, AppDbContext db) =>
{
    if (transactionRequest.Amount <= 0) return Results.BadRequest(new
    {
        error = "Amount must be greater than zero."
    });

    if (!Enum.IsDefined(transactionRequest.Type)) return Results.BadRequest(new
    {
        error = "Invalid Transaction Type provided."
    });

    var description = string.IsNullOrWhiteSpace(transactionRequest.Description) ? null : transactionRequest.Description.Trim();

    if (description != null && description.Length > Transaction.MaxDescriptionLength) return Results.BadRequest(new
    {
        error = "Description too long."
    });

    var monthlyBudget = await GetCurrentMonthlyBudgetAsync(db);
    if (monthlyBudget == null) return Results.Conflict(new
    {
        error = "Current monthly budget has not been initialized."
    });

    Transaction transaction = new()
    {
        Amount = transactionRequest.Amount,
        Description = description,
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
    var monthlyBudget = await GetCurrentMonthlyBudgetAsync(db);
    if (monthlyBudget != null)
    {
        return Results.Conflict(new
        {
            error = "Monthly budget already exists for the current month."
        });
    }

    await CreateCurrentMonthlyBudgetAsync(db);

    return Results.Created();
});

app.Run();

async Task<MonthlyBudget> CreateCurrentMonthlyBudgetAsync(AppDbContext db)
{
    decimal netSalary = builder.Configuration.GetValue<decimal>("Budget:NetSalary");
    decimal luxuriesPercentage = builder.Configuration.GetValue<decimal>("Budget:LuxuriesPercentage");
    decimal necessitiesPercentage = builder.Configuration.GetValue<decimal>("Budget:NecessitiesPercentage");

    MonthlyBudget monthlyBudget = new()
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

async Task<MonthlyBudget?> GetCurrentMonthlyBudgetAsync(AppDbContext db)
{
    var monthlyBudget = await db.MonthlyBudgets.SingleOrDefaultAsync(
        b => b.Year == DateTime.Today.Year &&
        b.Month == DateTime.Today.Month
    );

    return monthlyBudget;
}