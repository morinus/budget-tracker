namespace BudgetTracker.Contracts
{
    public class MonthlyTransactionsResponse
    {
        public List<TransactionResponse> Transactions { get; set; } = new();
    }
}
