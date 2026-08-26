using BudgetTracker.Contracts;
using BudgetTracker.Data;
using BudgetTracker.Model;

namespace BudgetTracker.Services
{
    public class TransactionData
    {
        public int Id { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

    public enum TransactionResultType
    {
        Success,
        InvalidAmount,
        InvalidType,
        BudgetMissing,
        DescriptionTooLong
    }

    public class TransactionResult
    {

        public TransactionData? Value { get; set; }
        public TransactionResultType ResultType { get; set; }

        public static TransactionResult CreateSuccessResult(Transaction transaction)
        {
            return new TransactionResult()
            {
                ResultType = TransactionResultType.Success,
                Value = new TransactionData()
                {
                    Id = transaction.Id,
                    Amount = transaction.Amount,
                    CreatedAt = transaction.CreatedAt,
                    Type = transaction.Type,
                    Description = transaction.Description
                }
            };
        }

        public static TransactionResult CreateFailureResult(TransactionResultType type)
        {
            return new TransactionResult() { ResultType = type };
        }
    }

    public class TransactionService
    {
        private readonly AppDbContext _db;
        private readonly BudgetService _budgetService;

        public TransactionService(AppDbContext db, BudgetService budgetService)
        {
            _db = db;
            _budgetService = budgetService;
        }

        public async Task<TransactionResult> AddTransactionAsync(CreateTransactionRequest request)
        {
            if (request.Amount <= 0) return TransactionResult.CreateFailureResult(TransactionResultType.InvalidAmount);

            if (!Enum.IsDefined(request.Type)) return TransactionResult.CreateFailureResult(TransactionResultType.InvalidType);

            var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            if (description != null && description.Length > Transaction.MaxDescriptionLength) return TransactionResult.CreateFailureResult(TransactionResultType.DescriptionTooLong);

            var monthlyBudget = await _budgetService.GetCurrentMonthlyBudgetAsync();
            if (monthlyBudget == null) return TransactionResult.CreateFailureResult(TransactionResultType.BudgetMissing);

            Transaction transaction = new()
            {
                Amount = request.Amount,
                Description = description,
                Type = request.Type,
                MonthlyBudget = monthlyBudget,
                CreatedAt = DateTimeOffset.UtcNow
            };

            _db.Transactions.Add(transaction);

            await _db.SaveChangesAsync();

            return TransactionResult.CreateSuccessResult(transaction);
        }


    }
}
