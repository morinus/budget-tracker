using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<Model.Transaction> Transactions { get; set; }
    public DbSet<Model.MonthlyBudget> MonthlyBudgets { get; set; }
}
