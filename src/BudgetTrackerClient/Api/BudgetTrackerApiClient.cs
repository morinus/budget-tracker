using BudgetTrackerClient.Contracts;
using System.Net.Http.Json;
using System.Text.Json;

namespace BudgetTrackerClient.Api
{
    public class BudgetTrackerApiClient
    {
        private readonly HttpClient _httpClient;

        public BudgetTrackerApiClient(HttpClient httpClient)
        {
            ArgumentNullException.ThrowIfNull(httpClient);

            _httpClient = httpClient;
        }

        public async Task<ApiResult<StatusResponse>> GetStatusAsync()
        {
            try
            {
                using var response = await _httpClient.GetAsync("http://localhost:5151/status");

                var body = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

                switch (response.StatusCode)
                {
                    case System.Net.HttpStatusCode.OK:
                        var statusResponse = JsonSerializer.Deserialize<StatusResponse>(body, options);

                        if (statusResponse == null) return ApiResult<StatusResponse>.Failure("Server returned null status.");

                        return ApiResult<StatusResponse>.Success(statusResponse);
                    case System.Net.HttpStatusCode.NotFound:
                        var errorResponse = JsonSerializer.Deserialize<ErrorResponse>(body, options);

                        if (string.IsNullOrWhiteSpace(errorResponse?.Error)) return ApiResult<StatusResponse>.Failure("Server returned 404 without a valid error message.");

                        return ApiResult<StatusResponse>.Failure(errorResponse.Error);
                    default:
                        return ApiResult<StatusResponse>.Failure($"Server returned: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                return ApiResult<StatusResponse>.Failure(
                    $"HTTP request failed: {ex.Message}");
            }
            catch (JsonException)
            {
                return ApiResult<StatusResponse>.Failure(
                    "Server returned invalid JSON.");
            }
        }

        public async Task<ApiResult> CreateMonthlyBudgetAsync()
        {
            try
            {
                using var response = await _httpClient.PostAsync("http://localhost:5151/monthly-budget", null);

                var body = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

                switch (response.StatusCode)
                {
                    case System.Net.HttpStatusCode.Created:
                        return ApiResult.Success();
                    case System.Net.HttpStatusCode.Conflict:
                        var errorResponse = JsonSerializer.Deserialize<ErrorResponse>(body, options);

                        if (string.IsNullOrWhiteSpace(errorResponse?.Error))
                            return ApiResult.Failure("Server returned 409 without a valid error message");

                        return ApiResult.Failure(errorResponse.Error);
                    default:
                        return ApiResult.Failure($"Server returned: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                return ApiResult.Failure(
                    $"HTTP request failed: {ex.Message}");
            }
            catch (JsonException)
            {
                return ApiResult.Failure(
                    "Server returned invalid JSON.");
            }
        }

        public async Task<ApiResult<TransactionResponse>> AddTransactionAsync(CreateTransactionRequest request)
        {
            try
            {
                using var response = await _httpClient.PostAsJsonAsync("http://localhost:5151/transactions", request);

                var body = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

                switch (response.StatusCode)
                {
                    case System.Net.HttpStatusCode.OK:
                        var transactionResponse = JsonSerializer.Deserialize<TransactionResponse>(body, options);

                        if (transactionResponse == null) return ApiResult<TransactionResponse>.Failure("Server returned null transaction.");

                        return ApiResult<TransactionResponse>.Success(transactionResponse);
                    case System.Net.HttpStatusCode.BadRequest:
                    case System.Net.HttpStatusCode.Conflict:
                        var errorResponse = JsonSerializer.Deserialize<ErrorResponse>(body, options);

                        if (string.IsNullOrWhiteSpace(errorResponse?.Error))
                            return ApiResult<TransactionResponse>.Failure($"Server returned {response.StatusCode} without a valid error message");

                        return ApiResult<TransactionResponse>.Failure(errorResponse.Error);
                    default:
                        return ApiResult<TransactionResponse>.Failure($"Server returned: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                return ApiResult<TransactionResponse>.Failure(
                    $"HTTP request failed: {ex.Message}");
            }
            catch (JsonException)
            {
                return ApiResult<TransactionResponse>.Failure(
                    "Server returned invalid JSON.");
            }
        }

        public async Task<ApiResult<MonthlyTransactionsResponse>> GetTransactionsAsync()
        {
            try
            {
                using var response = await _httpClient.GetAsync("http://localhost:5151/transactions");

                var body = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

                switch (response.StatusCode)
                {
                    case System.Net.HttpStatusCode.OK:
                        var transactionResponse = JsonSerializer.Deserialize<MonthlyTransactionsResponse>(body, options);

                        if (transactionResponse == null) return ApiResult<MonthlyTransactionsResponse>.Failure("Server returned null transactions response.");
                        if (transactionResponse.Transactions == null) return ApiResult<MonthlyTransactionsResponse>.Failure("Server returned null list of transactions.");

                        return ApiResult<MonthlyTransactionsResponse>.Success(transactionResponse);
                    case System.Net.HttpStatusCode.NotFound:
                        var errorResponse = JsonSerializer.Deserialize<ErrorResponse>(body, options);

                        if (string.IsNullOrWhiteSpace(errorResponse?.Error))
                            return ApiResult<MonthlyTransactionsResponse>.Failure($"Server returned {response.StatusCode} without a valid error message");

                        return ApiResult<MonthlyTransactionsResponse>.Failure(errorResponse.Error);
                    default:
                        return ApiResult<MonthlyTransactionsResponse>.Failure($"Server returned: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                return ApiResult<MonthlyTransactionsResponse>.Failure(
                    $"HTTP request failed: {ex.Message}");
            }
            catch (JsonException)
            {
                return ApiResult<MonthlyTransactionsResponse>.Failure(
                    "Server returned invalid JSON.");
            }
        }
    }
}
