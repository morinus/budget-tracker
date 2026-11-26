using BudgetTrackerClient.Api;

if (args.Length == 0)
{
    Console.WriteLine("Missing command.");
    return;
}

var apiKey = Environment.GetEnvironmentVariable("BUDGET_TRACKER_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Api key is not configured.");
    return;
}

var command = args[0];

var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Add("X-Api-Key", apiKey);

var apiClient = new BudgetTrackerApiClient(httpClient);

switch (command)
{
    case "status":
        var result = await apiClient.GetStatusAsync();

        if (result.IsSuccess)
        {
            Console.WriteLine("Remaining Luxury: " + result.Data!.LuxuryRemaining);
            Console.WriteLine("Remaining Necessities: " + result.Data!.NecessityRemaining);
        }
        else
        {
            Console.WriteLine(result.Error);
        }

        break;
    default:
        Console.WriteLine("Unknown command.");
        break;
}