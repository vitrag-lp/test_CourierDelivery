using Microsoft.Extensions.Logging;
using Polly;
using Polly.Extensions.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Infrastructure.Services
{
    public static class ResiliencePolicies
    {
        /// <summary>
        /// Exponential back-off retry: 3 attempts with 1s, 2s, 4s delays.
        /// </summary>
        public static IAsyncPolicy<HttpResponseMessage> RetryPolicy(ILogger logger) =>
            HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)),
                    onRetry: (outcome, delay, attempt, _) =>
                        logger.LogWarning(
                            "Retry {Attempt} after {Delay}ms — {Reason}",
                            attempt, delay.TotalMilliseconds,
                            outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString()));

        /// <summary>
        /// Circuit breaker: open after 5 consecutive failures, stay open for 30 seconds.
        /// </summary>
        public static IAsyncPolicy<HttpResponseMessage> CircuitBreakerPolicy(ILogger logger) =>
            HttpPolicyExtensions
                .HandleTransientHttpError()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 5,
                    durationOfBreak: TimeSpan.FromSeconds(30),
                    onBreak: (_, duration) => logger.LogWarning("Circuit OPEN for {Duration}s", duration.TotalSeconds),
                    onReset: () => logger.LogInformation("Circuit RESET — calls resuming"),
                    onHalfOpen: () => logger.LogInformation("Circuit HALF-OPEN — test call"));
    }
}
