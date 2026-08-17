using BudgetTracker.Contracts;
using BudgetTracker.Data;
using Microsoft.EntityFrameworkCore;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        var app = builder.Build();

        app.MapGet("/", () => "Hello World!");

        app.MapGet("/status", () => "Budget status");

        app.MapGet("/transactions", () => "Transactions history");

        app.MapPost("/transactions", (CreateTransactionRequest transactionRequest) =>
        {
            return transactionRequest;
        });

        app.Run();
    }
}