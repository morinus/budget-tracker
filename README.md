# Budget Tracker

#### Video Demo: https://www.youtube.com/watch?v=fSSc-sT5X2s

#### Description:

Budget Tracker is a personal finance application developed as my final project for Harvard's CS50x course. Its purpose is to help users manage their monthly income, track expenses, and monitor their remaining budget through a simple command-line interface.

The application divides expenses into two categories: necessities and luxuries. Monthly allowances are calculated based on the user's net salary and configurable budget percentages.

## Technologies

- C# and .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- HTTP and JSON
- xUnit
- Git and GitHub

## Project Structure

The solution consists of three projects:

- `src/BudgetTracker` — Backend REST API.
- `src/BudgetTrackerClient` — Command-line client.
- `tests/BudgetTracker.Tests` — Automated backend tests.

### Backend

The backend is responsible for business logic, authentication, validation, and database operations.

- `Program.cs` configures the application, dependency injection, database connection, services, and middleware.
- `Controllers/` contains the HTTP endpoints for managing monthly budgets, retrieving budget status, and managing transactions.
- `Services/` contains the business logic, separated from the HTTP controllers through service interfaces.
- `Model/` defines the monthly budget and transaction database entities.
- `Contracts/` contains the request and response DTOs used by the API.
- `Data/AppDbContext.cs` defines the Entity Framework Core database context.
- `Migrations/` contains database schema migrations and constraints.
- `Middleware/ApiKeyMiddleware.cs` handles API key authentication.
- `Configuration/BudgetOptions.cs` represents configurable budget settings.
- `appsettings.json` contains the database connection string and budget configuration.

### CLI Client

The command-line client communicates with the backend using HTTP requests.

- `Program.cs` handles command-line arguments, input validation, and output formatting.
- `Api/BudgetTrackerApiClient.cs` handles HTTP communication, JSON deserialization, and API error handling.
- `Contracts/` contains client-side DTOs and result types.

### Tests

The test project contains unit and integration tests covering controllers, business logic, database operations, API endpoints, and authentication.

## Design Decisions

I chose a client-server architecture to separate the user interface from the business logic and data storage. This allows the backend to support additional clients in the future without requiring changes to its core functionality.

SQLite was selected because it is lightweight and does not require a separate database server. Entity Framework Core provides database access and schema management through migrations.

Controllers and services are separated to improve maintainability and testability. Dependency injection allows dependencies to be supplied externally and replaced during testing.

The application uses decimal values for monetary amounts to avoid floating-point precision problems.

Database constraints help protect data integrity, including preventing duplicate monthly budgets and enforcing transaction description restrictions.

Request and response DTOs are separated from database entities to avoid exposing internal database structures through the API.

The CLI uses a result-based approach to represent successful and unsuccessful API operations. Expected failures are communicated through error messages, while HTTP communication and JSON exceptions are handled by the API client.

API key authentication provides a simple authentication mechanism suitable for this personal finance application. The key is stored outside the repository using .NET User Secrets and an environment variable.

## Installation

Requires the .NET 10 SDK.

Run the following commands from the repository root using PowerShell.

### Restore dependencies

```powershell
dotnet restore
```

### Install EF Core tools

```powershell
dotnet tool install --global dotnet-ef --version 10.0.11
```

Skip this step if a compatible version is already installed.

### Configure authentication

```powershell
dotnet user-secrets set "Authentication:ApiKey" "my-local-development-key" --project src/BudgetTracker
```

### Configure your budget

Edit the `Budget` section in `src/BudgetTracker/appsettings.json`.

```json
"Budget": {
    "NetSalary": 1200,
    "NecessitiesPercentage": 0.5,
    "LuxuriesPercentage": 0.3
}
```

### Initialize the database

```powershell
dotnet ef database update --project src/BudgetTracker
```

The SQLite database is generated locally and is not included in the repository.

## Running the Application

Start the backend:

```powershell
dotnet run --project src/BudgetTracker --urls http://localhost:5151
```

Open a second terminal in the repository root and configure the CLI authentication key:

```powershell
$env:BUDGET_TRACKER_API_KEY = "my-local-development-key"
```

## Available Commands

### Create a monthly budget

```powershell
dotnet run --project src/BudgetTrackerClient -- create-budget
```

### Display remaining budget

```powershell
dotnet run --project src/BudgetTrackerClient -- status
```

### Add a transaction

```powershell
dotnet run --project src/BudgetTrackerClient -- add-transaction 25.50 luxury "Dinner"
```

Supported transaction types are `luxury` and `necessity`. The description is optional.

### List monthly transactions

```powershell
dotnet run --project src/BudgetTrackerClient -- list-transactions
```

## Running Tests

```powershell
dotnet test
```

## AI Assistance

ChatGPT was used as a programming mentor throughout the development process, providing explanations, architectural guidance, code reviews, debugging assistance, and feedback on implementation decisions.
