using System.Net;

namespace BudgetTracker.Tests.Integration
{
    public class ApiKeyMiddlewareTests
    {
        [Fact]
        public async Task GetStatus_WithoutApiKey_ReturnsUnauthorized()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateClient();

            // Act
            var response = await client.GetAsync("/status");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetStatus_WithInvalidApiKey_ReturnsUnauthorized()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateClient();

            client.DefaultRequestHeaders.Add("X-Api-Key", "wrong-key");

            // Act
            var response = await client.GetAsync("/status");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetStatus_WithValidApiKey_ReachesController()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateAuthenticatedClient();

            factory.EnsureDatabaseCreated();

            // Act
            var response = await client.GetAsync("/status");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetStatus_WithDifferentCaseApiKey_ReturnsUnauthorized()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateClient();

            client.DefaultRequestHeaders.Add("X-Api-Key", "TEST-SECRET-KEY");

            // Act
            var response = await client.GetAsync("/status");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
