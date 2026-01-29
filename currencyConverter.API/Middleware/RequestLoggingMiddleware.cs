using System.Diagnostics;
using System.Security.Claims;
using Serilog.Context;

namespace CurrencyConverter.API.Middleware;

public class RequestLoggingMiddleware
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
        var stopwatch = Stopwatch.StartNew();
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? "unknown";
        var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var clientId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "anonymous";
        var method = context.Request.Method;
        var path = context.Request.Path + context.Request.QueryString;

        // Add structured properties to log context
        using (LogContext.PushProperty("ClientIP", clientIp))
        using (LogContext.PushProperty("ClientID", clientId))
        using (LogContext.PushProperty("HttpMethod", method))
        using (LogContext.PushProperty("Endpoint", path))
        {
            try
            {
                await _next(context);

                stopwatch.Stop();
                var statusCode = context.Response.StatusCode;

                _logger.LogInformation(
                    "Request completed: {Method} {Path} | Status: {StatusCode} | " +
                    "ClientIP: {ClientIP} | ClientID: {ClientID} | " +
                    "ResponseTime: {ResponseTime}ms",
                    method, path, statusCode, clientIp, clientId, stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex,
                    "Request failed: {Method} {Path} | ClientIP: {ClientIP} | ClientID: {ClientID} | " +
                    "ResponseTime: {ResponseTime}ms",
                    method, path, clientIp, clientId, stopwatch.ElapsedMilliseconds);
                throw;
            }
        }
    }
}
