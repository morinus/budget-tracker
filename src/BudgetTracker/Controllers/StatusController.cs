using BudgetTracker.Contracts;
using BudgetTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.Controllers
{
    [ApiController]
    [Route("status")]
    public class StatusController : ControllerBase
    {
        private readonly IBudgetService _budgetService;

        public StatusController(IBudgetService budgetService)
        {
            _budgetService = budgetService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStatusAsync()
        {
            var currentStatus = await _budgetService.GetCurrentStatusAsync();
            if (currentStatus == null) return NotFound(new
            {
                error = "Monthly budget not found."
            });

            return Ok(new StatusResponse
            {
                LuxuryRemaining = currentStatus.LuxuryRemaining,
                NecessityRemaining = currentStatus.NecessityRemaining
            });
        }
    }
}
