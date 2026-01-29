using Polly;
using Polly.Extensions.Http;
using System.Net;

namespace CurrencyConverter.API.Policies;

public static class ResiliencePolicies
{
    public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(int retryCount = 3)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == HttpStatusCode.TooManyRequests)
            .WaitAndRetryAsync(
                retryCount,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    // Retry logging can be added here if needed
                    // Context values can be accessed via context.TryGetValue<T>("key", out var value)
                });
    }

    public static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy(
        int failureThreshold = 5,
        int durationOfBreakSeconds = 30)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: failureThreshold,
                durationOfBreak: TimeSpan.FromSeconds(durationOfBreakSeconds),
                onBreak: (result, duration) =>
                {
                    // Log circuit breaker opened
                },
                onReset: () =>
                {
                    // Log circuit breaker reset
                },
                onHalfOpen: () =>
                {
                    // Log circuit breaker half-open
                });
    }

    public static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy(int timeoutSeconds = 10)
    {
        return Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(timeoutSeconds));
    }

    public static IAsyncPolicy<HttpResponseMessage> GetCombinedPolicy(
        IConfiguration configuration,
        ILogger logger)
    {
        var retryCount = int.Parse(configuration["Resilience:RetryCount"] ?? "3");
        var circuitBreakerThreshold = int.Parse(configuration["Resilience:CircuitBreakerFailureThreshold"] ?? "5");
        var circuitBreakerDuration = int.Parse(configuration["Resilience:CircuitBreakerDurationSeconds"] ?? "30");
        var timeoutSeconds = int.Parse(configuration["ExchangeRateProvider:TimeoutSeconds"] ?? "10");

        return Policy.WrapAsync(
            GetTimeoutPolicy(timeoutSeconds),
            GetCircuitBreakerPolicy(circuitBreakerThreshold, circuitBreakerDuration),
            GetRetryPolicy(retryCount)
        );
    }
}
