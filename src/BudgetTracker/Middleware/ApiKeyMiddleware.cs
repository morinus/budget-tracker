namespace BudgetTracker.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var expectedKey = _configuration["Authentication:ApiKey"];
            if (string.IsNullOrWhiteSpace(expectedKey))
            {
                throw new InvalidOperationException(
                    "Authentication Api key is not configured.");
            }

            context.Request.Headers.TryGetValue("X-Api-Key", out var providedKey);

            if (providedKey.Count != 1 || string.IsNullOrWhiteSpace(providedKey[0]))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            if (!string.Equals(expectedKey, providedKey[0], StringComparison.Ordinal))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            await _next(context);
        }
    }
}
