using System.Diagnostics;

namespace RoomBook.Api.Middleware;

/// <summary>Logs every request: method, path, status and duration. Never logs the body, which holds personal names.</summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var watch = Stopwatch.StartNew();
        await _next(context);
        _logger.LogInformation("{Method} {Path} -> {Status} in {Milliseconds} ms",
            context.Request.Method, context.Request.Path, context.Response.StatusCode, watch.ElapsedMilliseconds);
    }
}
