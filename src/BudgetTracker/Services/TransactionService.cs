using BudgetTracker.Contracts;
using BudgetTracker.Data;
using BudgetTracker.Model;
using Microsoft.EntityFrameworkCore;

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

    public enum AddTransactionResultType
    {
        Success,
        InvalidAmount,
        InvalidType,
        BudgetMissing,
        DescriptionTooLong
    }

    public enum GetTransactionsResultType
    {
        Success,
        BudgetMissing
    }

    public class AddTransactionResult
    {

        public TransactionData? Value { get; set; }
        public AddTransactionResultType ResultType { get; set; }

        public static AddTransactionResult CreateSuccessResult(Transaction transaction)
        {
            return new AddTransactionResult()
            {
                ResultType = AddTransactionResultType.Success,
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

        public static AddTransactionResult CreateFailureResult(AddTransactionResultType type)
        {
            return new AddTransactionResult() { ResultType = type };
        }
    }

    public class GetTransactionsResult
    {
        public IReadOnlyList<TransactionData>? Value { get; set; }
        public GetTransactionsResultType ResultType { get; set; }

        public static GetTransactionsResult CreateSuccessResult(TransactionData[] transactions)
        {
            return new GetTransactionsResult { Value = transactions, ResultType = GetTransactionsResultType.Success };
        }

        public static GetTransactionsResult CreateFailureResult(GetTransactionsResultType type)
        {
            return new GetTransactionsResult() { ResultType = type };
        }
    }

    public class TransactionService : ITransactionService
    {
        private readonly AppDbContext _db;

        public TransactionService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<AddTransactionResult> AddTransactionAsync(CreateTransactionRequest request)
        {
            if (request.Amount <= 0) return AddTransactionResult.CreateFailureResult(AddTransactionResultType.InvalidAmount);

            if (!Enum.IsDefined(request.Type)) return AddTransactionResult.CreateFailureResult(AddTransactionResultType.InvalidType);

            var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            if (description != null && description.Length > Transaction.MaxDescriptionLength) return AddTransactionResult.CreateFailureResult(AddTransactionResultType.DescriptionTooLong);

            var monthlyBudget = await _db.MonthlyBudgets.SingleOrDefaultAsync(
                b => b.Year == DateTime.Today.Year &&
                b.Month == DateTime.Today.Month
            );
            if (monthlyBudget == null) return AddTransactionResult.CreateFailureResult(AddTransactionResultType.BudgetMissing);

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

            return AddTransactionResult.CreateSuccessResult(transaction);
        }

        public async Task<GetTransactionsResult> GetTransactionsAsync()
        {
            var monthlyBudget = await _db.MonthlyBudgets.SingleOrDefaultAsync(
                b => b.Year == DateTime.Today.Year &&
                b.Month == DateTime.Today.Month
            );
            if (monthlyBudget == null) return GetTransactionsResult.CreateFailureResult(GetTransactionsResultType.BudgetMissing);

            var monthlyTransactions = await _db.Transactions
                .Where(t => t.MonthlyBudgetId == monthlyBudget.Id)
                .Select(t => new TransactionData()
                {
                    Id = t.Id,
                    CreatedAt = t.CreatedAt,
                    Type = t.Type,
                    Amount = t.Amount,
                    Description = t.Description
                })
                .ToListAsync();

            var sortedMonthlyTransactions = monthlyTransactions
                .OrderByDescending(t => t.CreatedAt)
                .ToArray();

            return GetTransactionsResult.CreateSuccessResult(sortedMonthlyTransactions);
        }
    }
}
