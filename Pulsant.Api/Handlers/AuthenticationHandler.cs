namespace Pulsant.Api.Handlers;

/// <summary>
/// Adds the headers the Pulsant API requires on every request: the API key as <c>Auth</c>, <c>Accept: application/json</c>
/// and a <c>User-Agent</c>. The key never travels in the URL. The options are copied at construction.
/// </summary>
internal sealed class AuthenticationHandler : DelegatingHandler
{
	internal const string AuthHeader = "Auth";

	private readonly string _apiKey;
	private readonly string _userAgent;

	public AuthenticationHandler(PulsantClientOptions options)
	{
		_apiKey = options.ApiKey!.Trim();
		_userAgent = string.IsNullOrWhiteSpace(options.UserAgent) ? DefaultUserAgent : options.UserAgent.Trim();
	}

	/// <summary><c>Pulsant.Api/&lt;assembly version&gt;</c>.</summary>
	internal static string DefaultUserAgent { get; } = $"Pulsant.Api/{typeof(AuthenticationHandler).Assembly.GetName().Version?.ToString(3) ?? "1.0.0"}";

	/// <inheritdoc />
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		request.Headers.Remove(AuthHeader);
		request.Headers.TryAddWithoutValidation(AuthHeader, _apiKey);
		request.Headers.Accept.Clear();
		request.Headers.Accept.ParseAdd("application/json");
		request.Headers.UserAgent.Clear();
		request.Headers.TryAddWithoutValidation("User-Agent", _userAgent);
		return base.SendAsync(request, cancellationToken);
	}
}
