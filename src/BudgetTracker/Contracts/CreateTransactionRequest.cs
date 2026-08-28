using BudgetTracker.Model;

namespace BudgetTracker.Contracts
{
    public class CreateTransactionRequest
    {
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}
