namespace BudgetTracker.Services
{
    public interface IBudgetService
    {
        Task<BudgetStatus?> GetCurrentStatusAsync();
        Task<CreateBudgetResult> CreateCurrentMonthlyBudgetAsync();
    }
}
