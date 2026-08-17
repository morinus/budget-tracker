using BudgetTracker.Model;

namespace BudgetTracker.Contracts
{
    public class TransactionResponse
    {
        public int Id { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}
