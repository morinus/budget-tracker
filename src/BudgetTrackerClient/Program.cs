using BudgetTrackerClient.Api;
using BudgetTrackerClient.Contracts;
using System.Globalization;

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
    case "add-transaction":
        if (args.Length < 3 || args.Length > 4)
        {
            Console.WriteLine("Invalid arguments.");
            break;
        }

        var parsed = decimal.TryParse(args[1], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount);
        if (!parsed || amount <= 0)
        {
            Console.WriteLine("Invalid amount.");
            break;
        }
        var enumParsed = Enum.TryParse<TransactionType>(args[2], true, out var enumType);
        if (!enumParsed || !Enum.GetNames<TransactionType>().Contains(args[2], StringComparer.OrdinalIgnoreCase))
        {
            Console.WriteLine("Invalid transaction type.");
            break;
        }

        var createTransactionRequest = new CreateTransactionRequest
        {
            Amount = amount,
            Type = enumType,
            Description = args.Length == 4 ? args[3] : null,
        };

        var addTransactionResult = await apiClient.AddTransactionAsync(createTransactionRequest);

        if (addTransactionResult.IsSuccess)
        {
            Console.WriteLine("Transaction added successfully.");

            var data = addTransactionResult.Data!;
            Console.WriteLine(
                $"ID: {data.Id}\n" +
                $"Created at: {data.CreatedAt}\n" +
                $"Amount: {data.Amount}\n" +
                $"Type: {data.Type}");
            if (data.Description != null) Console.WriteLine($"Description: {data.Description}");
        }
        else
        {
            Console.WriteLine($"Add Transaction failed: {addTransactionResult.Error}");
        }

        break;
    default:
        Console.WriteLine("Unknown command.");
        break;
}