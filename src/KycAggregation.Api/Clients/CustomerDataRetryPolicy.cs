using System.Net;
using Polly;

namespace KycAggregation.Api.Clients;

public static class CustomerDataRetryPolicy
{
    public const int RetryCount = 3;

    public static IAsyncPolicy<HttpResponseMessage> Create(ILogger logger)
    {
        return Policy
            .HandleResult<HttpResponseMessage>(response => response.StatusCode == HttpStatusCode.TooManyRequests)
            .WaitAndRetryAsync(
                RetryCount,
                (_, outcome, _) => GetDelay(outcome.Result),
                (outcome, delay, retryAttempt, _) =>
                {
                    logger.LogWarning(
                        "Customer Data API rate limit hit. Retry {RetryAttempt} of {RetryCount} after {DelaySeconds} seconds.",
                        retryAttempt,
                        RetryCount,
                        delay.TotalSeconds);

                    return Task.CompletedTask;
                });
    }

    public static TimeSpan GetDelay(HttpResponseMessage? response)
    {
        var retryAfter = response?.Headers.RetryAfter;

        if (retryAfter?.Delta is TimeSpan delta)
        {
            return delta > TimeSpan.Zero ? delta : TimeSpan.Zero;
        }

        if (retryAfter?.Date is DateTimeOffset date)
        {
            var remaining = date - DateTimeOffset.UtcNow;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }

        return TimeSpan.FromSeconds(2);
    }
}
