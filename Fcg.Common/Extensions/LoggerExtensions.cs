using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Fcg.Common.Extensions
{
    public static class LoggerExtensions
    {
        public static void LogService(
            this ILogger logger,
            string serviceName,
            string action,
            string status,
            string message,
            object? identifiers = null,
            Exception? exception = null)
        {
            var traceId = Activity.Current?.TraceId.ToString() ?? string.Empty;

            if (exception != null)
            {
                logger.LogError(exception,
                    "[{Service}] [{Action}] [{Status}] {Message} TraceId: {TraceId} Identifiers: {@Identifiers}",
                    serviceName, action, status, message, traceId, identifiers);
            }
            else
            {
                logger.LogWarning(
                    "[{Service}] [{Action}] [{Status}] {Message} TraceId: {TraceId} Identifiers: {@Identifiers}",
                    serviceName, action, status, message, traceId, identifiers);
            }
        }
    }
}
