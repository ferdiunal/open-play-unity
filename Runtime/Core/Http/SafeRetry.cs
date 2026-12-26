using System;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Support;

namespace OpenPlay.Http
{
    /// <summary>
    /// Sends a request again after a failure that says nothing about the request itself. Only for a request that is safe to repeat: a query, or a command with
    /// an <c>Idempotency-Key</c>. The same rules as in the other SDKs.
    /// </summary>
    internal static class SafeRetry
    {
        /// <summary>How many extra attempts a request gets when the caller does not say.</summary>
        internal const int DefaultRetries = 2;

        private const int FirstDelayMs = 200;
        private const int MaxDelayMs = 2000;

        /// <summary>Whether the failure can go away by itself: no answer, a busy server, or the same command still running.</summary>
        internal static bool IsTransient(OpenPlayException error)
        {
            switch (error.Kind)
            {
                case ErrorKind.Network:
                case ErrorKind.Timeout:
                    return true;
                case ErrorKind.UnknownOutcome:
                    // A command whose answer was lost; its own cancellation is told apart by the caller's token.
                    return error.DeliveryState == DeliveryState.Uncertain;
            }
            if (error.Code == "idempotency_in_flight") return true;
            switch (error.Status)
            {
                case 408:
                case 500:
                case 502:
                case 503:
                case 504:
                    return true;
                default:
                    return false;
            }
        }

        internal static async Task<T> RunAsync<T>(HttpPipeline pipeline, string method, string path, int maxRetries, Func<int, Task<T>> send, CancellationToken cancellationToken)
        {
            for (var attempt = 1; ; attempt++)
            {
                OpenPlayException failure;
                try
                {
                    return await send(attempt);
                }
                catch (OpenPlayException error) when (attempt <= maxRetries && !cancellationToken.IsCancellationRequested && IsTransient(error))
                {
                    failure = error;
                }
                try
                {
                    await pipeline.Scheduler.DelayAsync(TimeSpan.FromMilliseconds(Math.Min(FirstDelayMs << Math.Min(attempt - 1, 8), MaxDelayMs)), cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    // The caller gave up while waiting. A command that may have been applied keeps saying so.
                    if (failure.DeliveryState == DeliveryState.Uncertain) throw failure;
                    throw new OpenPlayException(ErrorKind.Cancelled, null, attempt, null, failure.Operation);
                }
                pipeline.Diagnostics.Retry(method, path, attempt + 1, failure);
            }
        }
    }
}
