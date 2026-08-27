using BudgetTracker.Configuration;
using BudgetTracker.Data;
using BudgetTracker.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BudgetTracker.Services
{
    public class BudgetStatus
    {
        public decimal LuxuryRemaining { get; set; }
        public decimal NecessityRemaining { get; set; }
    }

    public enum CreateBudgetResultType
    {
        Success,
        AlreadyExists
    }

    public class CreateBudgetResult
    {
        public CreateBudgetResultType Type { get; set; }

        public static CreateBudgetResult CreateSuccessResult(MonthlyBudget budget)
        {
            return new CreateBudgetResult { Type = CreateBudgetResultType.Success };
        }

        public static CreateBudgetResult CreateFailureResult()
        {
            return new CreateBudgetResult { Type = CreateBudgetResultType.AlreadyExists };
        }
    }

    public class BudgetService
    {
        private readonly AppDbContext _db;
        private readonly BudgetOptions _options;

        public BudgetService(AppDbContext db, IOptions<BudgetOptions> options)
        {
            _db = db;
            _options = options.Value;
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

        public async Task<CreateBudgetResult> CreateCurrentMonthlyBudgetAsync()
        {
            var currentMonthlyBudget = await GetCurrentMonthlyBudgetAsync();
            if (currentMonthlyBudget != null) return CreateBudgetResult.CreateFailureResult();

            decimal netSalary = _options.NetSalary;
            decimal luxuriesPercentage = _options.LuxuriesPercentage;
            decimal necessitiesPercentage = _options.NecessitiesPercentage;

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

            _db.MonthlyBudgets.Add(monthlyBudget);

            await _db.SaveChangesAsync();

            return CreateBudgetResult.CreateSuccessResult(monthlyBudget);
        }
    }
}
