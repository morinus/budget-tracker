using BudgetTracker.Contracts;
using BudgetTracker.Controllers;
using BudgetTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BudgetTracker.Tests.Controllers
{
    public class StatusControllerTests
    {
        [Fact]
        public async Task GetStatusAsync_BudgetDoesntExist_ReturnsNotFound()
        {
            // Arrange
            var budgetServiceMock = new Mock<IBudgetService>();

            budgetServiceMock
                .Setup(service => service.GetCurrentStatusAsync())
                .ReturnsAsync((BudgetStatus?)null);

            var controller = new StatusController(budgetServiceMock.Object);

            // Act
            var result = await controller.GetStatusAsync();

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task GetStatusAsync_BudgetExists_ReturnsCorrectInformation()
        {
            // Arrange
            var budgetServiceMock = new Mock<IBudgetService>();

            budgetServiceMock
                .Setup(service => service.GetCurrentStatusAsync())
                .ReturnsAsync(new BudgetStatus
                {
                    LuxuryRemaining = 123m,
                    NecessityRemaining = 456m
                });

            var controller = new StatusController(budgetServiceMock.Object);

            // Act
            var result = await controller.GetStatusAsync();

            // Assert
            var okResponse = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResponse.StatusCode);

            var payload = Assert.IsType<StatusResponse>(okResponse.Value);

            Assert.Equal(123m, payload.LuxuryRemaining);
            Assert.Equal(456m, payload.NecessityRemaining);
        }
    }
}
