using BudgetTracker.Contracts;

namespace BudgetTracker.Services
{
    public interface ITransactionService
    {
        Task<AddTransactionResult> AddTransactionAsync(CreateTransactionRequest request);
        Task<GetTransactionsResult> GetTransactionsAsync();
    }
}
