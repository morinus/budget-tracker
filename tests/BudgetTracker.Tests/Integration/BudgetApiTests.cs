using BudgetTracker.Contracts;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.Integration
{
    public class BudgetApiTests
    {
        [Fact]
        public async Task CreateMonthlyBudget_BudgetDoesNotExist_ReturnsCreated()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateClient();

            factory.EnsureDatabaseCreated();

            // Act
            var response = await client.PostAsync("/monthly-budget", null);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreateMonthlyBudget_BudgetExists_ReturnsConflict()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateClient();

            factory.EnsureDatabaseCreated();

            var createResponse = await client.PostAsync("/monthly-budget", null);
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            // Act
            var response = await client.PostAsync("/monthly-budget", null);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task GetStatus_BudgetDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateClient();

            factory.EnsureDatabaseCreated();

            // Act
            var response = await client.GetAsync("/status");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetStatus_BudgetExists_ReturnsCorrectStatus()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateClient();

            factory.EnsureDatabaseCreated();

            var createResponse = await client.PostAsync("/monthly-budget", null);
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            // Act
            var response = await client.GetAsync("/status");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var status = await response.Content.ReadFromJsonAsync<StatusResponse>();

            Assert.NotNull(status);

            Assert.Equal(600m, status.LuxuryRemaining);
            Assert.Equal(1000m, status.NecessityRemaining);
        }
    }
}
