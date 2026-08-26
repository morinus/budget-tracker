using BudgetTracker.Contracts;
using BudgetTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.Controllers
{
    [ApiController]
    [Route("transactions")]
    public class TransactionsController : ControllerBase
    {
        private readonly TransactionService _transactionService;

        public TransactionsController(TransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost]
        public async Task<IActionResult> AddTransactionAsync(CreateTransactionRequest request)
        {
            var transactionResult = await _transactionService.AddTransactionAsync(request);

            if (transactionResult.ResultType != TransactionResultType.Success)
            {
                switch (transactionResult.ResultType)
                {
                    case TransactionResultType.InvalidType:
                        return BadRequest(new { error = "Invalid Transaction Type provided." });
                    case TransactionResultType.InvalidAmount:
                        return BadRequest(new { error = "Amount must be greater than zero." });
                    case TransactionResultType.BudgetMissing:
                        return Conflict(new { error = "Current monthly budget has not been initialized." });
                    case TransactionResultType.DescriptionTooLong:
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
        public async Task<IActionResult> GetTransactionsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
