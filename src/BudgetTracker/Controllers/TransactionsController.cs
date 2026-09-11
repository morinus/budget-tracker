using BudgetTracker.Contracts;
using BudgetTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.Controllers
{
    [ApiController]
    [Route("transactions")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost]
        public async Task<IActionResult> AddTransactionAsync(CreateTransactionRequest request)
        {
            var transactionResult = await _transactionService.AddTransactionAsync(request);

            if (transactionResult.ResultType != AddTransactionResultType.Success)
            {
                switch (transactionResult.ResultType)
                {
                    case AddTransactionResultType.InvalidType:
                        return BadRequest(new { error = "Invalid Transaction Type provided." });
                    case AddTransactionResultType.InvalidAmount:
                        return BadRequest(new { error = "Amount must be greater than zero." });
                    case AddTransactionResultType.BudgetMissing:
                        return Conflict(new { error = "Current monthly budget has not been initialized." });
                    case AddTransactionResultType.DescriptionTooLong:
                        return BadRequest(new { error = "Description too long." });
                }
            }

            return Ok(new TransactionResponse()
            {
                Id = transactionResult.Value!.Id,
                CreatedAt = transactionResult.Value.CreatedAt,
                Type = transactionResult.Value.Type,
                Amount = transactionResult.Value.Amount,
                Description = transactionResult.Value.Description
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentMonthTransactionsAsync()
        {
            var getTransactionsResult = await _transactionService.GetTransactionsAsync();
            if (getTransactionsResult.ResultType != GetTransactionsResultType.Success)
                return Conflict(new { error = "Current monthly budget has not been initialized" });

            var transactionResponses = getTransactionsResult.Value!
                .Select(t => new TransactionResponse()
                {
                    Id = t.Id,
                    Type = t.Type,
                    Amount = t.Amount,
                    CreatedAt = t.CreatedAt,
                    Description = t.Description
                })
                .ToList();

            return Ok(new MonthlyTransactionsResponse()
            {
                Transactions = transactionResponses
            });
        }
    }
}
