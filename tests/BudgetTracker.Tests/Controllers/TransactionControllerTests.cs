using BudgetTracker.Contracts;
using BudgetTracker.Controllers;
using BudgetTracker.Model;
using BudgetTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BudgetTracker.Tests.Controllers
{
    public class TransactionControllerTests
    {
        [Fact]
        public async Task GetCurrentMonthTransactionsAsync_BudgetDoesntExist_ReturnsNotFound()
        {
            // Arrange
            var transactionServiceMock = new Mock<ITransactionService>();

            transactionServiceMock
                .Setup(service => service.GetTransactionsAsync())
                .ReturnsAsync(GetTransactionsResult.CreateFailureResult(GetTransactionsResultType.BudgetMissing));

            var controller = new TransactionsController(transactionServiceMock.Object);

            // Act
            var result = await controller.GetCurrentMonthTransactionsAsync();

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task GetCurrentMonthTransactionsAsync_TransactionsExist_ReturnsCorrectTransactions()
        {
            // Arrange
            var transactionServiceMock = new Mock<ITransactionService>();

            var transactionData = new TransactionData[]
            {
                new() {
                    Id = 11,
                    Amount = 25m,
                    CreatedAt = new DateTimeOffset(2026, 1, 15, 12, 30, 0, TimeSpan.Zero),
                    Description = "Transaction 1",
                    Type = TransactionType.Luxury
                },
                new() {
                    Id = 22,
                    Amount = 10m,
                    CreatedAt = new DateTimeOffset(2026, 1, 15, 13, 30, 0, TimeSpan.Zero),
                    Description = "Transaction 2",
                    Type = TransactionType.Necessity
                }
            };

            transactionServiceMock
                .Setup(service => service.GetTransactionsAsync())
                .ReturnsAsync(GetTransactionsResult.CreateSuccessResult(transactionData));

            var controller = new TransactionsController(transactionServiceMock.Object);

            // Act
            var result = await controller.GetCurrentMonthTransactionsAsync();

            // Assert
            var okObjectResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okObjectResult.StatusCode);

            var payload = Assert.IsType<MonthlyTransactionsResponse>(okObjectResult.Value);

            Assert.NotNull(payload.Transactions);

            Assert.Equal(2, payload.Transactions.Count);

            Assert.Equal(transactionData[0].Amount, payload.Transactions[0].Amount);
            Assert.Equal(transactionData[0].Description, payload.Transactions[0].Description);
            Assert.Equal(transactionData[0].Type, payload.Transactions[0].Type);
            Assert.Equal(transactionData[0].CreatedAt, payload.Transactions[0].CreatedAt);
            Assert.Equal(transactionData[0].Id, payload.Transactions[0].Id);

            Assert.Equal(transactionData[1].Amount, payload.Transactions[1].Amount);
            Assert.Equal(transactionData[1].Description, payload.Transactions[1].Description);
            Assert.Equal(transactionData[1].Type, payload.Transactions[1].Type);
            Assert.Equal(transactionData[1].CreatedAt, payload.Transactions[1].CreatedAt);
            Assert.Equal(transactionData[1].Id, payload.Transactions[1].Id);
        }

        [Theory]
        [InlineData(AddTransactionResultType.InvalidType)]
        [InlineData(AddTransactionResultType.InvalidAmount)]
        [InlineData(AddTransactionResultType.DescriptionTooLong)]
        public async Task AddTransactionAsync_ValidationFailure_ReturnsBadRequest(AddTransactionResultType resultType)
        {
            // Arrange
            var transactionServiceMock = new Mock<ITransactionService>();

            transactionServiceMock
                .Setup(service => service.AddTransactionAsync(It.IsAny<CreateTransactionRequest>()))
                .ReturnsAsync(AddTransactionResult.CreateFailureResult(resultType));

            var controller = new TransactionsController(transactionServiceMock.Object);

            // Act
            var result = await controller.AddTransactionAsync(new CreateTransactionRequest());

            // Assert
            var badRequestResponse = Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(400, badRequestResponse.StatusCode);
        }

        [Fact]
        public async Task AddTransactionAsync_BudgetMissing_ReturnsConflict()
        {
            // Arrange
            var transactionServiceMock = new Mock<ITransactionService>();

            transactionServiceMock
                .Setup(service => service.AddTransactionAsync(It.IsAny<CreateTransactionRequest>()))
                .ReturnsAsync(AddTransactionResult.CreateFailureResult(AddTransactionResultType.BudgetMissing));

            var controller = new TransactionsController(transactionServiceMock.Object);

            // Act
            var result = await controller.AddTransactionAsync(new CreateTransactionRequest());

            // Assert
            var conflictRequestResponse = Assert.IsType<ConflictObjectResult>(result);

            Assert.Equal(409, conflictRequestResponse.StatusCode);
        }

        [Fact]
        public async Task AddTransactionAsync_ServiceSucceeds_ReturnsCorrectTransaction()
        {
            // Arrange
            var transactionServiceMock = new Mock<ITransactionService>();

            var transaction = new Transaction
            {
                Amount = 11m,
                CreatedAt = new DateTimeOffset(2026, 1, 15, 13, 30, 0, TimeSpan.Zero),
                Description = "Test",
                Id = 22,
                Type = TransactionType.Luxury
            };

            transactionServiceMock
                .Setup(service => service.AddTransactionAsync(It.IsAny<CreateTransactionRequest>()))
                .ReturnsAsync(AddTransactionResult.CreateSuccessResult(transaction));

            var controller = new TransactionsController(transactionServiceMock.Object);

            // Act
            var result = await controller.AddTransactionAsync(new CreateTransactionRequest());

            // Assert
            var okRequestResponse = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okRequestResponse.StatusCode);

            var payload = Assert.IsType<TransactionResponse>(okRequestResponse.Value);

            Assert.Equal(transaction.Amount, payload.Amount);
            Assert.Equal(transaction.Description, payload.Description);
            Assert.Equal(transaction.Type, payload.Type);
            Assert.Equal(transaction.Id, payload.Id);
            Assert.Equal(transaction.CreatedAt, payload.CreatedAt);
        }
    }
}
