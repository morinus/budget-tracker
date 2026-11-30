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

using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Add("X-Api-Key", apiKey);

var apiClient = new BudgetTrackerApiClient(httpClient);

switch (command)
{
    case "status":
        var getStatusResult = await apiClient.GetStatusAsync();

        if (getStatusResult.IsSuccess)
        {
            Console.WriteLine("Remaining Luxury: " + getStatusResult.Data!.LuxuryRemaining);
            Console.WriteLine("Remaining Necessities: " + getStatusResult.Data!.NecessityRemaining);
        }
        else
        {
            Console.WriteLine(getStatusResult.Error);
        }

        break;
    case "create-budget":
        var createBudgetResult = await apiClient.CreateMonthlyBudgetAsync();

        if (createBudgetResult.IsSuccess)
        {
            Console.WriteLine("Monthly budget successfully created.");
        }
        else
        {
            Console.WriteLine(createBudgetResult.Error);
        }

        break;
    default:
        Console.WriteLine("Unknown command.");
        break;
}