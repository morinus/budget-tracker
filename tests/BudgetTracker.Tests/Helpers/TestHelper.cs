using BudgetTracker.Configuration;
using BudgetTracker.Model;
using Microsoft.Extensions.Options;

namespace BudgetTracker.Tests.Helpers
{
    public class TestHelper
    {
        public static async Task<MonthlyBudget> CreateMonthlyBudgetAsync(TestDatabase testDatabase)
        {
            var monthlyBudget = new MonthlyBudget()
            {
                Year = DateTime.Today.Year,
                Month = DateTime.Today.Month
            };

            testDatabase.Context.MonthlyBudgets.Add(monthlyBudget);
            await testDatabase.Context.SaveChangesAsync();

            return monthlyBudget;
        }

        public static IOptions<BudgetOptions> CreateBudgetOptions()
        {
            var budgetOptions = Options.Create(new BudgetOptions
            {
                NetSalary = 2000m,
                LuxuriesPercentage = 0.3m,
                NecessitiesPercentage = 0.5m
            });

            return budgetOptions;
        }
    }
}
