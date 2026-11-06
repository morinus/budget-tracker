using BudgetTrackerClient.Contracts;
using System.Text.Json;


var apiKey = Environment.GetEnvironmentVariable("BUDGET_TRACKER_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Api key is not configured.");
    return;
}

using var client = new HttpClient();

client.DefaultRequestHeaders.Add(
    "X-Api-Key", apiKey);

try
{
    using var response = await client.GetAsync("http://localhost:5151/status");

    var body = await response.Content.ReadAsStringAsync();

    Console.WriteLine(response.StatusCode);

    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var result = JsonSerializer.Deserialize<ErrorResponse>(body, options);

        if (!string.IsNullOrWhiteSpace(result?.Error))
        {
            Console.WriteLine(result.Error);
        }
        else
        {
            Console.WriteLine("Server returned 404 without a valid error message.");
        }

    }
    else
    {
        Console.WriteLine(body);
    }
}
catch (HttpRequestException e)
{
    Console.WriteLine(e.Message);
}
catch (JsonException)
{
    Console.WriteLine("Invalid JSON received.");
}
