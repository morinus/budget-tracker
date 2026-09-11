using BudgetTracker.Model;
using BudgetTracker.Services;
using BudgetTracker.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Tests.Services
{
    public class BudgetServiceTests
    {
        [Fact]
        public async Task GetCurrentStatusAsync_NoCurrentBudget_ReturnsNull()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var options = TestHelper.CreateBudgetOptions();

            var service = new BudgetService(testDatabase.Context, options);

            // Act
            var result = await service.GetCurrentStatusAsync();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetCurrentStatusAsync_NoTransactions_ReturnsAllowancePlusRollover()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var budget = await TestHelper.CreateMonthlyBudgetAsync(testDatabase);

            budget.LuxuryAllowance = 500m;
            budget.LuxuryRollover = 50m;

            budget.NecessitiesAllowance = 1000m;
            budget.NecessitiesRollover = 250m;

            await testDatabase.Context.SaveChangesAsync();

            var options = TestHelper.CreateBudgetOptions();

            var service = new BudgetService(testDatabase.Context, options);

            // Act
            var result = await service.GetCurrentStatusAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1250m, result.NecessityRemaining);
            Assert.Equal(550m, result.LuxuryRemaining);
        }

        [Fact]
        public async Task GetCurrentStatusAsync_LuxuryAndNecessityTransactions_ReturnsCorrectRemainingAmounts()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var options = TestHelper.CreateBudgetOptions();

            var budget = await TestHelper.CreateMonthlyBudgetAsync(testDatabase);

            budget.LuxuryAllowance = 500m;
            budget.LuxuryRollover = 50m;

            budget.NecessitiesAllowance = 1000m;
            budget.NecessitiesRollover = 25m;

            var service = new BudgetService(testDatabase.Context, options);

            var luxuryTransaction = new Transaction
            {
                Amount = 50m,
                CreatedAt = DateTimeOffset.UtcNow,
                Description = "Description",
                Type = TransactionType.Luxury,
                MonthlyBudget = budget
            };

            var necessityTransaction = new Transaction
            {
                Amount = 250m,
                CreatedAt = DateTimeOffset.UtcNow,
                Description = "Description",
                Type = TransactionType.Necessity,
                MonthlyBudget = budget
            };

            testDatabase.Context.Transactions.Add(luxuryTransaction);
            testDatabase.Context.Transactions.Add(necessityTransaction);

            await testDatabase.Context.SaveChangesAsync();

            // Act
            var result = await service.GetCurrentStatusAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(500m, result.LuxuryRemaining);
            Assert.Equal(775m, result.NecessityRemaining);
        }

        [Fact]
        public async Task GetCurrentStatusAsync_LuxuryTransactionsAcrossDifferentBudgets_UsesOnlyCurrentBudgetTransactions()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var currentBudget = await TestHelper.CreateMonthlyBudgetAsync(testDatabase);
            currentBudget.LuxuryAllowance = 600m;
            currentBudget.LuxuryRollover = 0m;

            var previousMonth = DateTime.Today.AddMonths(-1);

            var previousBudget = new MonthlyBudget()
            {
                Year = previousMonth.Year,
                Month = previousMonth.Month
            };

            testDatabase.Context.MonthlyBudgets.Add(previousBudget);
            await testDatabase.Context.SaveChangesAsync();

            var options = TestHelper.CreateBudgetOptions();

            var service = new BudgetService(testDatabase.Context, options);

            var transaction = new Transaction
            {
                Amount = 20m,
                CreatedAt = DateTimeOffset.UtcNow,
                Description = "Test",
                Type = TransactionType.Luxury,
                MonthlyBudget = currentBudget
            };

            var previousTransaction = new Transaction
            {
                Amount = 50m,
                CreatedAt = DateTimeOffset.UtcNow,
                Description = "Test",
                Type = TransactionType.Luxury,
                MonthlyBudget = previousBudget
            };

            testDatabase.Context.Transactions.Add(transaction);
            testDatabase.Context.Transactions.Add(previousTransaction);

            await testDatabase.Context.SaveChangesAsync();

            // Act
            var result = await service.GetCurrentStatusAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(580m, result.LuxuryRemaining);
        }

        [Fact]
        public async Task CreateCurrentMonthlyBudgetAsync_CurrentBudgetAlreadyExists_ReturnsAlreadyExists()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            await TestHelper.CreateMonthlyBudgetAsync(testDatabase);

            var options = TestHelper.CreateBudgetOptions();

            var service = new BudgetService(testDatabase.Context, options);

            // Act
            var result = await service.CreateCurrentMonthlyBudgetAsync();

            // Assert
            Assert.Single(testDatabase.Context.MonthlyBudgets);
            Assert.Equal(CreateBudgetResultType.AlreadyExists, result.Type);
        }

        [Fact]
        public async Task CreateCurrentMonthlyBudgetAsync_PreviousMonthBudgetExists_CreatesCurrentBudget()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var options = TestHelper.CreateBudgetOptions();

            var previousMonth = DateTime.Today.AddMonths(-1);
            var previousBudget = new MonthlyBudget
            {
                Month = previousMonth.Month,
                Year = previousMonth.Year
            };

            testDatabase.Context.MonthlyBudgets.Add(previousBudget);
            await testDatabase.Context.SaveChangesAsync();

            var service = new BudgetService(testDatabase.Context, options);

            // Act
            var result = await service.CreateCurrentMonthlyBudgetAsync();

            // Assert
            Assert.Equal(CreateBudgetResultType.Success, result.Type);

            _ = await testDatabase.Context.MonthlyBudgets.SingleAsync(
                b => b.Month == DateTime.Today.Month &&
                b.Year == DateTime.Today.Year);
        }

        [Fact]
        public async Task CreateCurrentMonthlyBudgetAsync_ValidOptions_CreatesBudgetWithExpectedValues()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var options = TestHelper.CreateBudgetOptions();

            var service = new BudgetService(testDatabase.Context, options);

            // Act
            var result = await service.CreateCurrentMonthlyBudgetAsync();

            // Assert
            Assert.Equal(CreateBudgetResultType.Success, result.Type);

            var savedBudget = await testDatabase.Context.MonthlyBudgets.SingleAsync();

            Assert.Equal(1000m, savedBudget.NecessitiesAllowance);
            Assert.Equal(0m, savedBudget.NecessitiesRollover);
            Assert.Equal(600m, savedBudget.LuxuryAllowance);
            Assert.Equal(0m, savedBudget.LuxuryRollover);
            Assert.Equal(2000m, savedBudget.NetSalary);
            Assert.Equal(DateTime.Today.Year, savedBudget.Year);
            Assert.Equal(DateTime.Today.Month, savedBudget.Month);
        }
    }
}
