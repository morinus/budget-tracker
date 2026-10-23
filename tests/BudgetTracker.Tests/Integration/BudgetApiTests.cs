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

            using var client = factory.CreateAuthenticatedClient();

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

            using var client = factory.CreateAuthenticatedClient();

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

            using var client = factory.CreateAuthenticatedClient();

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

            using var client = factory.CreateAuthenticatedClient();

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

        [Fact]
        public async Task AddTransaction_ValidLuxuryTransaction_UpdatesRemainingBudget()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateAuthenticatedClient();

            factory.EnsureDatabaseCreated();

            var createResponse = await client.PostAsync("/monthly-budget", null);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var content = new CreateTransactionRequest
            {
                Amount = 100m,
                Description = "Test description",
                Type = Model.TransactionType.Luxury
            };

            // Act
            var response = await client.PostAsJsonAsync("/transactions", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var statusHttpResponse = await client.GetAsync("/status");

            Assert.Equal(HttpStatusCode.OK, statusHttpResponse.StatusCode);

            var status = await statusHttpResponse.Content.ReadFromJsonAsync<StatusResponse>();

            Assert.NotNull(status);

            Assert.Equal(500m, status.LuxuryRemaining);
            Assert.Equal(1000m, status.NecessityRemaining);
        }

        [Fact]
        public async Task AddTransaction_BudgetDoesNotExist_ReturnsConflict()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateAuthenticatedClient();

            factory.EnsureDatabaseCreated();

            var content = new CreateTransactionRequest
            {
                Amount = 100m,
                Description = "Test description",
                Type = Model.TransactionType.Luxury
            };

            // Act
            var response = await client.PostAsJsonAsync("/transactions", content);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task GetTransactions_AfterAddingTransaction_ReturnsSavedTransaction()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateAuthenticatedClient();

            factory.EnsureDatabaseCreated();

            var createResponse = await client.PostAsync("/monthly-budget", null);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var content = new CreateTransactionRequest
            {
                Amount = 100m,
                Description = "Test description",
                Type = Model.TransactionType.Luxury
            };

            var postResponse = await client.PostAsJsonAsync("/transactions", content);

            Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);

            // Act
            var response = await client.GetAsync("/transactions");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var transactionsResponse = await response.Content.ReadFromJsonAsync<MonthlyTransactionsResponse>();

            Assert.NotNull(transactionsResponse);

            var transaction = Assert.Single(transactionsResponse.Transactions);

            Assert.Equal(content.Amount, transaction.Amount);
            Assert.Equal(content.Description, transaction.Description);
            Assert.Equal(content.Type, transaction.Type);
        }

        [Fact]
        public async Task GetTransactions_BudgetExistsButNoTransactions_ReturnsEmptyList()
        {
            // Arrange
            using var factory = new BudgetTrackerWebApplicationFactory();

            using var client = factory.CreateAuthenticatedClient();

            factory.EnsureDatabaseCreated();

            var createResponse = await client.PostAsync("/monthly-budget", null);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            // Act
            var response = await client.GetAsync("/transactions");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var transactionsResponse = await response.Content.ReadFromJsonAsync<MonthlyTransactionsResponse>();

            Assert.NotNull(transactionsResponse);

            Assert.Empty(transactionsResponse.Transactions);
        }
    }
}
