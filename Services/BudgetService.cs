using BudgetTracker.Data;
using BudgetTracker.Model;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services
{
    public class BudgetStatus
    {
        public decimal LuxuryRemaining { get; set; }
        public decimal NecessityRemaining { get; set; }
    }

    public class BudgetService
    {
        private readonly AppDbContext _db;

        public BudgetService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<BudgetStatus?> GetCurrentStatusAsync()
        {
            var monthlyBudget = await GetCurrentMonthlyBudgetAsync();
            if (monthlyBudget == null) return null;

            decimal luxurySpent = await _db.Transactions.Where(t => t.MonthlyBudgetId == monthlyBudget.Id && t.Type == TransactionType.Luxury).SumAsync(t => t.Amount);
            decimal necessitiesSpent = await _db.Transactions.Where(t => t.MonthlyBudgetId == monthlyBudget.Id && t.Type == TransactionType.Necessity).SumAsync(t => t.Amount);
            decimal luxuryRemaining = monthlyBudget.LuxuryAllowance + monthlyBudget.LuxuryRollover - luxurySpent;
            decimal necessityRemaining = monthlyBudget.NecessitiesAllowance + monthlyBudget.NecessitiesRollover - necessitiesSpent;

            return new BudgetStatus() { LuxuryRemaining = luxuryRemaining, NecessityRemaining = necessityRemaining };
        }

        public async Task<MonthlyBudget?> GetCurrentMonthlyBudgetAsync()
        {
            return await _db.MonthlyBudgets.SingleOrDefaultAsync(
                b => b.Year == DateTime.Today.Year &&
                b.Month == DateTime.Today.Month
            );
        }
    }
}
