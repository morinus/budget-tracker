using BudgetTracker.Contracts;
using BudgetTracker.Data;
using BudgetTracker.Model;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/status", () => "Budget status");

app.MapGet("/transactions", () => "Transactions history");

app.MapPost("/transactions", async (CreateTransactionRequest transactionRequest, AppDbContext db) =>
{
    var monthlyBudget = await db.MonthlyBudgets.SingleOrDefaultAsync(
        b => b.Year == DateTime.Today.Year &&
        b.Month == DateTime.Today.Month
    );

    if (monthlyBudget == null)
    {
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
            NecessitiesAllowance = netSalary * necessitiesPercentage
        };

        db.MonthlyBudgets.Add(monthlyBudget);
    }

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

    return response;
});

app.Run();
