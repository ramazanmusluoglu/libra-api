using System.Diagnostics;
using System.Security.Claims;

namespace Libra.Api.Middleware
{
    public sealed class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/health"))
            {
                await _next(context);
                return;
            }

            var stopwatch = Stopwatch.StartNew();

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                string? userId = context.User.FindFirstValue("sub");

                _logger.LogInformation(
                    "HTTP {RequestMethod} {RequestPath} responded " +
                    "{StatusCode} in {ElapsedMilliseconds} ms. " +
                    "TraceId: {TraceId}, UserId: {UserId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    stopwatch.Elapsed.TotalMilliseconds,
                    context.TraceIdentifier,
                    userId);
            }
        }
    }
}
