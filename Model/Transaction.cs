namespace BudgetTracker.Model;

public enum TransactionType
{
    Luxury,
    Necessity
}

public class Transaction
{
    public int Id { get; set; }
    public int MonthlyBudgetId { get; set; }
    public MonthlyBudget MonthlyBudget { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}