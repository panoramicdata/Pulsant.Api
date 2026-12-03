using Microsoft.Extensions.Logging;
using System.Diagnostics.CodeAnalysis;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Pulsant.Api;

/// <summary>
/// Configuration for <see cref="PulsantClient"/>. The values are read once when the client is constructed; changing this
/// object afterwards does not affect an existing client.
/// </summary>
/// <remarks>
/// The <see cref="ApiKey"/> is sent in the <c>Auth</c> header of every request, never in the URL. Generate one in the
/// Pulsant customer portal (generating a new key expires the old one at once).
/// </remarks>
[SuppressMessage("Major Bug", "S3928:Parameter names used into ArgumentException constructors should match an existing one", Justification = "The options object is the argument: Validate names the invalid option property in ParamName, a contract OptionsTests and ClientTests pin.")]
public sealed partial class PulsantClientOptions
{
	/// <summary>The base URL of the Pulsant Customer API.</summary>
	public static string DefaultBaseUrl { get; } = "https://portal.pulsant.com/api/";

	private static readonly TimeSpan MaxTimerDuration = TimeSpan.FromMilliseconds(int.MaxValue);

	/// <summary>
	/// The absolute base URL of the API. Defaults to <see cref="DefaultBaseUrl"/>; endpoint paths (<c>tickets</c>,
	/// <c>services</c>...) are appended to it, so a path prefix is kept. It must not contain credentials, a query string or
	/// a fragment.
	/// </summary>
	public string BaseUrl { get; set; } = DefaultBaseUrl;

	/// <summary>The API key of your Pulsant portal user, sent as the <c>Auth</c> header.</summary>
	public string? ApiKey { get; set; }

	/// <summary>
	/// The <c>User-Agent</c> header, which the API requires on every request. Defaults to <c>Pulsant.Api/&lt;version&gt;</c>.
	/// </summary>
	public string? UserAgent { get; set; }

	/// <summary>
	/// When <see langword="true"/>, the client refuses (with <see cref="PulsantReadOnlyException"/>, before anything is
	/// sent) every request other than GET and HEAD: adding or replying to a ticket, adding or removing a ticket subscriber,
	/// and editing a service description. The API has no read-only POSTs.
	/// </summary>
	public bool IsReadOnly { get; set; }

	/// <summary>
	/// The SHA-256 thumbprint (hex, case and separators ignored) of a server certificate to trust even when it fails normal
	/// validation, such as an intercepting proxy's certificate. Other certificates are still validated normally. Ignored when
	/// <see cref="ServerCertificateValidationCallback"/> is set, and when an inner <see cref="HttpMessageHandler"/> is
	/// supplied to the client.
	/// </summary>
	public string? TrustedServerCertificateThumbprint { get; set; }

	/// <summary>
	/// Full control over server certificate validation. Takes precedence over <see cref="TrustedServerCertificateThumbprint"/>.
	/// Ignored when an inner <see cref="HttpMessageHandler"/> is supplied to the client.
	/// </summary>
	public Func<X509Certificate2?, X509Chain?, SslPolicyErrors, bool>? ServerCertificateValidationCallback { get; set; }

	/// <summary>
	/// HTTP timeout per attempt, covering sending the request and receiving the response headers. It does not include
	/// retry back-off. An attempt that exceeds it raises a <see cref="TimeoutException"/>; caller cancellation still raises
	/// <see cref="OperationCanceledException"/>. Must be greater than zero and at most <see cref="int.MaxValue"/>
	/// milliseconds (about 24.8 days).
	/// </summary>
	public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);

	/// <summary>
	/// Maximum retries of a transient failure. Any verb is retried on 429 and 503; other 5xx responses are retried only for
	/// idempotent verbs (GET, HEAD, PUT, DELETE), never POST. A 403 (which Pulsant also uses for ticket rate limiting) is
	/// never retried. A connection that could not be established (refused, reset during the TLS handshake, or a name that
	/// did not resolve) is retried for any verb, since nothing was sent.
	/// </summary>
	public int MaxRetries { get; set; } = 3;

	/// <summary>Initial back-off, doubled on each retry (up to <see cref="MaxRetryDelay"/>). Must not be negative.</summary>
	public TimeSpan RetryBaseDelay { get; set; } = TimeSpan.FromSeconds(1);

	/// <summary>
	/// The longest single wait before a retry. A 429 or 503 whose <c>Retry-After</c> asks for longer is not retried: it
	/// raises <see cref="PulsantApiException"/> at once, carrying <see cref="PulsantApiException.RetryAfter"/>. Must be
	/// greater than zero and at most <see cref="int.MaxValue"/> milliseconds.
	/// </summary>
	public TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromSeconds(60);

	/// <summary>
	/// Optional logger. The API key and query strings (which can carry search text) are never logged; only the method and
	/// path are.
	/// </summary>
	public ILogger? Logger { get; set; }

	internal void Validate()
	{
		ValidateBaseUrl();
		ValidateHeaderValue(ApiKey, nameof(ApiKey), required: true);
		ValidateHeaderValue(UserAgent, nameof(UserAgent), required: false);
		_ = PulsantClient.NormalizeThumbprint(TrustedServerCertificateThumbprint);
		ArgumentOutOfRangeException.ThrowIfNegative(MaxRetries);
		// The upper bounds are those of CancellationTokenSource.CancelAfter and Task.Delay, which would otherwise throw on
		// the first request rather than here.
		ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(Timeout, TimeSpan.Zero);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(Timeout, MaxTimerDuration);
		ArgumentOutOfRangeException.ThrowIfLessThan(RetryBaseDelay, TimeSpan.Zero);
		ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(MaxRetryDelay, TimeSpan.Zero);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(MaxRetryDelay, MaxTimerDuration);
	}

	private void ValidateBaseUrl()
	{
		// Absolute alone is not enough: on Linux a rooted path such as "/relative/path" parses as a file:// URI.
		if (!Uri.TryCreate(BaseUrl, UriKind.Absolute, out var baseUri)
			|| (baseUri.Scheme != Uri.UriSchemeHttp && baseUri.Scheme != Uri.UriSchemeHttps))
		{
			throw new ArgumentException("BaseUrl must be an absolute http or https URL.", nameof(BaseUrl));
		}

		// HttpClient never sends user info, and it would appear in logs and exception messages that show the URL.
		if (baseUri.UserInfo.Length > 0)
		{
			throw new ArgumentException("BaseUrl must not contain credentials: set ApiKey.", nameof(BaseUrl));
		}

		// Endpoint paths are appended to BaseUrl, which a query string or fragment would swallow.
		if (baseUri.Query.Length > 0 || baseUri.Fragment.Length > 0)
		{
			throw new ArgumentException("BaseUrl must not have a query string or fragment.", nameof(BaseUrl));
		}
	}

	// Header values are added without validation, so a CR or LF would inject a header of its own.
	private static void ValidateHeaderValue(string? value, string name, bool required)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			if (required)
			{
				throw new ArgumentException($"{name} is required.", name);
			}

			return;
		}

		if (value.Any(char.IsControl))
		{
			throw new ArgumentException($"{name} must not contain control characters.", name);
		}
	}
}
