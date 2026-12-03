using System.Net;

namespace Pulsant.Api;

/// <summary>Raised when Pulsant returns a non-success response.</summary>
/// <param name="statusCode">The HTTP status code.</param>
/// <param name="message">
/// The exception message: the error text Pulsant returned (a JSON <c>message</c>, <c>error</c>, <c>detail</c>,
/// <c>reason</c> or <c>error_message</c>, else the plain-text body), or a fallback naming the status.
/// </param>
/// <param name="retryAfter">How long Pulsant asked the caller to wait (<c>Retry-After</c>), if it said.</param>
public sealed class PulsantApiException(HttpStatusCode statusCode, string message, TimeSpan? retryAfter)
	: Exception(message)
{
	/// <summary>The HTTP status code.</summary>
	public HttpStatusCode StatusCode { get; } = statusCode;

	/// <summary>
	/// How long Pulsant asked the caller to wait before trying again (from <c>Retry-After</c>, typically on a 429 when
	/// the rate limit is exhausted), or <see langword="null"/> when it did not say.
	/// </summary>
	public TimeSpan? RetryAfter { get; } = retryAfter;
}
