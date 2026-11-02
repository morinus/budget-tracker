using BudgetTracker.Configuration;
using BudgetTracker.Data;
using BudgetTracker.Middleware;
using BudgetTracker.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.Configure<BudgetOptions>(
    builder.Configuration.GetSection("Budget"));

builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

builder.Services.AddControllers();

var app = builder.Build();

var authenticationKey = app.Configuration["Authentication:ApiKey"];

if (string.IsNullOrWhiteSpace(authenticationKey))
{
    throw new InvalidOperationException(
        "Authentication Api key is not configured.");
}

app.UseMiddleware<ApiKeyMiddleware>();

app.MapControllers();

app.Run();

public partial class Program { }