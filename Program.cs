using BudgetTracker.Configuration;
using BudgetTracker.Data;
using BudgetTracker.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.Configure<BudgetOptions>(
    builder.Configuration.GetSection("Budget"));

builder.Services.AddScoped<BudgetService>();
builder.Services.AddScoped<TransactionService>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();