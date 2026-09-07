using BudgetTracker.Contracts;
using BudgetTracker.Model;
using BudgetTracker.Services;
using BudgetTracker.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Tests.Services
{
    public class TransactionServiceTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public async Task AddTransactionAsync_InvalidAmount_ReturnsInvalidAmount(decimal amount)
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var service = new TransactionService(testDatabase.Context);

            var request = new CreateTransactionRequest
            {
                Amount = amount
            };

            // Act
            var result = await service.AddTransactionAsync(request);

            // Assert
            Assert.Equal(AddTransactionResultType.InvalidAmount, result.ResultType);
        }

        [Fact]
        public async Task AddTransactionAsync_InvalidType_ReturnsInvalidType()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var service = new TransactionService(testDatabase.Context);

            var request = new CreateTransactionRequest
            {
                Amount = 10,
                Type = (TransactionType)12
            };

            // Act
            var result = await service.AddTransactionAsync(request);

            // Assert
            Assert.Equal(AddTransactionResultType.InvalidType, result.ResultType);
        }

        [Fact]
        public async Task AddTransactionAsync_DescriptionTooLong_ReturnsDescriptionTooLong()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var service = new TransactionService(testDatabase.Context);

            var request = new CreateTransactionRequest
            {
                Amount = 10,
                Type = TransactionType.Luxury,
                Description = new string('a', Transaction.MaxDescriptionLength + 1)
            };

            // Act
            var result = await service.AddTransactionAsync(request);

            // Assert
            Assert.Equal(AddTransactionResultType.DescriptionTooLong, result.ResultType);
        }

        [Fact]
        public async Task AddTransactionAsync_BudgetMissing_ReturnsBudgetMissing()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var service = new TransactionService(testDatabase.Context);

            var request = new CreateTransactionRequest
            {
                Amount = 10,
                Type = TransactionType.Luxury,
                Description = "Test transaction"
            };

            // Act
            var result = await service.AddTransactionAsync(request);

            // Assert
            Assert.Equal(AddTransactionResultType.BudgetMissing, result.ResultType);
        }

        [Fact]
        public async Task AddTransactionAsync_ValidRequest_ReturnsSuccess()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var monthlyBudget = await TestHelper.CreateMonthlyBudgetAsync(testDatabase);

            var service = new TransactionService(testDatabase.Context);

            var request = new CreateTransactionRequest
            {
                Amount = 10,
                Type = TransactionType.Luxury,
                Description = "Test transaction"
            };

            // Act
            var result = await service.AddTransactionAsync(request);

            // Assert
            Assert.Equal(AddTransactionResultType.Success, result.ResultType);
            Assert.NotNull(result.Value);

            var value = result.Value;

            Assert.Equal(request.Amount, value.Amount);
            Assert.Equal(request.Description, value.Description);

            var savedTransaction = await testDatabase.Context.Transactions.SingleAsync();

            Assert.Equal(monthlyBudget.Id, savedTransaction.MonthlyBudgetId);
            Assert.Equal(request.Amount, savedTransaction.Amount);
            Assert.Equal(request.Description, savedTransaction.Description);
            Assert.Equal(request.Type, savedTransaction.Type);
            Assert.True(value.Id > 0);
            Assert.Equal(request.Type, value.Type);
        }

        [Theory]
        [InlineData("   Test")]
        [InlineData(" Test ")]
        [InlineData("Test    ")]
        public async Task AddTransactionAsync_DescriptionWithSurroundingWhitespace_TrimsDescription(string description)
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            await TestHelper.CreateMonthlyBudgetAsync(testDatabase);

            var service = new TransactionService(testDatabase.Context);

            var request = new CreateTransactionRequest
            {
                Amount = 10,
                Type = TransactionType.Luxury,
                Description = description
            };

            // Act
            var result = await service.AddTransactionAsync(request);

            // Assert
            Assert.Equal(AddTransactionResultType.Success, result.ResultType);
            Assert.NotNull(result.Value);
            Assert.Equal("Test", result.Value.Description);

            var savedTransaction = await testDatabase.Context.Transactions.SingleAsync();

            Assert.Equal("Test", savedTransaction.Description);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task AddTransactionAsync_EmptyOrWhitespaceDescription_NormalizesDescriptionToNull(string? description)
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            await TestHelper.CreateMonthlyBudgetAsync(testDatabase);

            var service = new TransactionService(testDatabase.Context);

            var request = new CreateTransactionRequest
            {
                Amount = 10,
                Type = TransactionType.Luxury,
                Description = description
            };

            // Act
            var result = await service.AddTransactionAsync(request);

            // Assert
            Assert.Equal(AddTransactionResultType.Success, result.ResultType);
            Assert.NotNull(result.Value);
            Assert.Null(result.Value.Description);

            var savedTransaction = await testDatabase.Context.Transactions.SingleAsync();

            Assert.Null(savedTransaction.Description);
        }

        [Fact]
        public async Task GetTransactionsAsync_BudgetMissing_ReturnsResultTypeBudgetMissing()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var service = new TransactionService(testDatabase.Context);

            // Act
            var result = await service.GetTransactionsAsync();

            // Assert
            Assert.Equal(GetTransactionsResultType.BudgetMissing, result.ResultType);
        }

        [Fact]
        public async Task GetTransactionsAsync_NoTransactions_ReturnsEmptyCollection()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            await TestHelper.CreateMonthlyBudgetAsync(testDatabase);

            var service = new TransactionService(testDatabase.Context);

            // Act
            var result = await service.GetTransactionsAsync();

            // Assert
            Assert.NotNull(result.Value);
            Assert.Empty(result.Value);
            Assert.Equal(GetTransactionsResultType.Success, result.ResultType);
        }

        [Fact]
        public async Task GetTransactionsAsync_CurrentBudgetHasTransaction_ReturnsTransaction()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var service = new TransactionService(testDatabase.Context);

            var monthlyBudget = await TestHelper.CreateMonthlyBudgetAsync(testDatabase);

            var transaction = new Transaction()
            {
                Amount = 5,
                Description = "Description",
                Type = TransactionType.Luxury,
                MonthlyBudget = monthlyBudget,
                CreatedAt = DateTimeOffset.UtcNow
            };

            testDatabase.Context.Transactions.Add(transaction);
            await testDatabase.Context.SaveChangesAsync();

            // Act
            var result = await service.GetTransactionsAsync();

            // Assert
            Assert.NotNull(result.Value);
            Assert.Single(result.Value);
            Assert.Equal(GetTransactionsResultType.Success, result.ResultType);
            Assert.Equal(transaction.Amount, result.Value[0].Amount);
            Assert.Equal(transaction.Description, result.Value[0].Description);
            Assert.Equal(transaction.CreatedAt, result.Value[0].CreatedAt);
            Assert.Equal(transaction.Id, result.Value[0].Id);
            Assert.Equal(transaction.Type, result.Value[0].Type);
        }

        [Fact]
        public async Task GetTransactionsAsync_MultipleMonthlyBudgets_ReturnsCurrentBudgetTransactions()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var monthlyBudget = await TestHelper.CreateMonthlyBudgetAsync(testDatabase);

            var previousMonth = DateTime.Today.AddMonths(-1);
            var oldMonthlyBudget = new MonthlyBudget
            {
                Year = previousMonth.Year,
                Month = previousMonth.Month
            };

            var transaction = new Transaction()
            {
                Amount = 5,
                Description = "Description",
                Type = TransactionType.Luxury,
                MonthlyBudget = monthlyBudget,
                CreatedAt = DateTimeOffset.UtcNow
            };

            var newestTransaction = new Transaction()
            {
                Amount = 5,
                Description = "Description",
                Type = TransactionType.Luxury,
                MonthlyBudget = monthlyBudget,
                CreatedAt = DateTimeOffset.UtcNow
            };


            var previousMonthTransaction = new Transaction()
            {
                Amount = 5,
                Description = "Description",
                Type = TransactionType.Luxury,
                MonthlyBudget = oldMonthlyBudget,
                CreatedAt = DateTimeOffset.UtcNow
            };

            testDatabase.Context.Transactions.Add(transaction);
            testDatabase.Context.Transactions.Add(newestTransaction);
            testDatabase.Context.Transactions.Add(previousMonthTransaction);
            testDatabase.Context.MonthlyBudgets.Add(oldMonthlyBudget);

            await testDatabase.Context.SaveChangesAsync();

            var service = new TransactionService(testDatabase.Context);

            // Act
            var result = await service.GetTransactionsAsync();

            // Assert
            Assert.Equal(GetTransactionsResultType.Success, result.ResultType);
            Assert.NotNull(result.Value);
            Assert.Equal(2, result.Value.Count);

            Assert.Contains(result.Value, t => t.Id == transaction.Id);
            Assert.Contains(result.Value, t => t.Id == newestTransaction.Id);
            Assert.DoesNotContain(result.Value, t => t.Id == previousMonthTransaction.Id);
        }

        [Fact]
        public async Task GetTransactionsAsync_MultipleTransactionsInBudget_ReturnsCorrectOrder()
        {
            // Arrange
            await using var testDatabase = await TestDatabase.CreateAsync();

            var monthlyBudget = await TestHelper.CreateMonthlyBudgetAsync(testDatabase);

            var now = DateTimeOffset.UtcNow;

            var transaction = new Transaction()
            {
                Amount = 5,
                Description = "Description",
                Type = TransactionType.Luxury,
                MonthlyBudget = monthlyBudget,
                CreatedAt = now
            };

            var oldTransaction = new Transaction()
            {
                Amount = 5,
                Description = "Description",
                Type = TransactionType.Luxury,
                MonthlyBudget = monthlyBudget,
                CreatedAt = now.AddHours(-1)
            };

            testDatabase.Context.Transactions.Add(transaction);
            testDatabase.Context.Transactions.Add(oldTransaction);

            await testDatabase.Context.SaveChangesAsync();

            var service = new TransactionService(testDatabase.Context);

            // Act
            var result = await service.GetTransactionsAsync();

            // Assert
            Assert.Equal(GetTransactionsResultType.Success, result.ResultType);
            Assert.NotNull(result.Value);
            Assert.Equal(2, result.Value.Count);
            Assert.Equal(transaction.Id, result.Value[0].Id);
            Assert.Equal(oldTransaction.Id, result.Value[1].Id);
        }
    }
}
