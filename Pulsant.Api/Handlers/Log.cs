using Microsoft.Extensions.Logging;

namespace Pulsant.Api.Handlers;

/// <summary>Source-generated log messages. Only methods and paths are logged, never query strings or credentials.</summary>
internal static partial class Log
{
	[LoggerMessage(EventId = 1, Level = LogLevel.Debug, Message = "Pulsant {Method} {Path} (attempt {Attempt})")]
	public static partial void Sending(ILogger logger, HttpMethod method, string path, int attempt);

	[LoggerMessage(EventId = 2, Level = LogLevel.Warning, Message = "Pulsant returned {Status} for {Method} {Path}; retrying in {Delay}")]
	public static partial void Retrying(ILogger logger, int status, HttpMethod method, string path, TimeSpan delay);

	[LoggerMessage(EventId = 3, Level = LogLevel.Warning, Message = "Pulsant connection failed ({Error}) for {Method} {Path}; retrying in {Delay}")]
	public static partial void RetryingConnection(ILogger logger, HttpRequestError error, HttpMethod method, string path, TimeSpan delay);

	[LoggerMessage(EventId = 4, Level = LogLevel.Warning, Message = "Pulsant returned {Status} for {Method} {Path} asking to wait {RetryAfter}, longer than MaxRetryDelay; not retrying")]
	public static partial void RetryAfterTooLong(ILogger logger, int status, HttpMethod method, string path, TimeSpan retryAfter);
}
