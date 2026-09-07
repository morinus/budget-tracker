using BudgetTracker.Model;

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
    }
}
