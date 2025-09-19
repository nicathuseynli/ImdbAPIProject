using System.Net;
using System.Text.Json;

namespace Watchlist.API.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

                if (context.Response.HasStarted)
                {
                    _logger.LogWarning("Response has already started, skipping middleware handling.");
                    throw;
                }

                context.Response.ContentType = "application/json";

                var response = context.Response;
                var statusCode = HttpStatusCode.InternalServerError;
                var errorMessage = "Unexpected server error";

                // Authentication və authorization xətaları
                if (ex is UnauthorizedAccessException)
                {
                    statusCode = HttpStatusCode.Unauthorized; // 401
                    errorMessage = "Unauthorized access";
                }
                else if (ex is InvalidOperationException && ex.Message.Contains("forbidden", StringComparison.OrdinalIgnoreCase))
                {
                    statusCode = HttpStatusCode.Forbidden; // 403
                    errorMessage = "Forbidden access";
                }

                response.StatusCode = (int)statusCode;

                var errorResponse = new
                {
                    error = errorMessage,
                    traceId = context.TraceIdentifier
                };

                var json = JsonSerializer.Serialize(errorResponse);
                await response.WriteAsync(json);
            }
        }
    }
}
