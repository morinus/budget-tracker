using BudgetTracker.Controllers;
using BudgetTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BudgetTracker.Tests.Controllers
{
    public class BudgetControllerTests
    {
        [Fact]
        public async Task CreateMonthlyBudgetAsync_BudgetAlreadyExists_ReturnsConflict()
        {
            // Arrange
            var budgetServiceMock = new Mock<IBudgetService>();

            budgetServiceMock
                .Setup(service => service.CreateCurrentMonthlyBudgetAsync())
                .ReturnsAsync(CreateBudgetResult.CreateFailureResult());

            var controller = new BudgetController(budgetServiceMock.Object);

            // Act
            var result = await controller.CreateMonthlyBudgetAsync();

            // Assert
            var conflictResult = Assert.IsType<ConflictObjectResult>(result);
            Assert.Equal(409, conflictResult.StatusCode);
        }

        [Fact]
        public async Task CreateMonthlyBudgetAsync_CreateSucceeds_ReturnsCreated()
        {
            // Arrange
            var budgetServiceMock = new Mock<IBudgetService>();

            budgetServiceMock
                .Setup(service => service.CreateCurrentMonthlyBudgetAsync())
                .ReturnsAsync(CreateBudgetResult.CreateSuccessResult());

            var controller = new BudgetController(budgetServiceMock.Object);

            // Act
            var result = await controller.CreateMonthlyBudgetAsync();

            // Assert
            var successResult = Assert.IsType<CreatedResult>(result);
            Assert.Equal(201, successResult.StatusCode);
        }
    }
}
