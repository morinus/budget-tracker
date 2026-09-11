using BudgetTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.Controllers
{
    [ApiController]
    [Route("monthly-budget")]
    public class BudgetController : ControllerBase
    {
        private readonly IBudgetService _budgetService;

        public BudgetController(IBudgetService budgetService)
        {
            _budgetService = budgetService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMonthlyBudgetAsync()
        {
            var monthlyBudgetResult = await _budgetService.CreateCurrentMonthlyBudgetAsync();
            if (monthlyBudgetResult.Type == CreateBudgetResultType.AlreadyExists) return Conflict(new
            {
                error = "Monthly budget already exists for the current month."
            });

            return Created();
        }
    }
}
