using BudgetTracker.Model;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<MonthlyBudget> MonthlyBudgets { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<MonthlyBudget>()
            .HasIndex(m => new { m.Year, m.Month })
            .IsUnique();
    }
}
