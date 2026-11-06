using System.Security.Cryptography;
using System.Text;

namespace BudgetTracker.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly byte[] _expectedBytes;

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;

            var expectedKey = configuration["Authentication:ApiKey"];

            if (string.IsNullOrWhiteSpace(expectedKey))
            {
                throw new InvalidOperationException(
                    "Authentication Api key is not configured.");
            }

            _expectedBytes = Encoding.UTF8.GetBytes(expectedKey);
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Request.Headers.TryGetValue("X-Api-Key", out var providedKey);

            string? key = providedKey.Count == 1 ? providedKey[0] : null;

            if (string.IsNullOrWhiteSpace(key))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            byte[] providedBytes = Encoding.UTF8.GetBytes(key);

            if (!CryptographicOperations.FixedTimeEquals(providedBytes, _expectedBytes))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            await _next(context);
        }
    }
}
