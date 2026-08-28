namespace BudgetTracker.Model;

public class MonthlyBudget
{
    public int Id { get; set; }
    public ICollection<Model.Transaction> Transactions { get; set; } = [];
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal NecessitiesAllowance { get; set; }
    public decimal NecessitiesRollover { get; set; }
    public decimal LuxuryAllowance { get; set; }
    public decimal LuxuryRollover { get; set; }
    public decimal NetSalary { get; set; }
}