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
httpClient.BaseAddress = new Uri("http://localhost:5151");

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
            PrintTransaction(data);
        }
        else
        {
            Console.WriteLine($"Add Transaction failed: {addTransactionResult.Error}");
        }

        break;
    case "list-transactions":
        var monthlyTransactionsResult = await apiClient.GetTransactionsAsync();

        if (monthlyTransactionsResult.IsSuccess)
        {
            var transactions = monthlyTransactionsResult.Data!.Transactions;

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions found for the current month.");
                break;
            }

            foreach (var transaction in transactions)
            {
                PrintTransaction(transaction);
            }
        }
        else
        {
            Console.WriteLine(monthlyTransactionsResult.Error);
        }

        break;
    default:
        Console.WriteLine("Unknown command.");
        break;
}

static void PrintTransaction(TransactionResponse transaction)
{
    Console.WriteLine(
                $"ID: {transaction.Id}\n" +
                $"Created at: {transaction.CreatedAt}\n" +
                $"Amount: {transaction.Amount}\n" +
                $"Type: {transaction.Type}");
    if (transaction.Description != null) Console.WriteLine($"Description: {transaction.Description}");
    Console.WriteLine();
}