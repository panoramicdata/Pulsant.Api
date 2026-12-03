using Microsoft.Extensions.Configuration;

namespace Pulsant.Api.IntegrationTest;

/// <summary>
/// A read-only <see cref="PulsantClient"/> for the live Pulsant Customer API, configured from user secrets or environment
/// variables.
/// </summary>
/// <remarks>
/// Requires <c>Pulsant:ApiKey</c>; <c>Pulsant:BaseUrl</c> is optional and defaults to
/// <see cref="PulsantClientOptions.DefaultBaseUrl"/>. Set the key with
/// <c>dotnet user-secrets set Pulsant:ApiKey &lt;key&gt; --project Pulsant.Api.IntegrationTest</c>, or as
/// <c>Pulsant__ApiKey</c> in the environment. A missing key fails the tests with a message naming it; nothing is skipped.
/// </remarks>
public sealed class PulsantFixture : IDisposable
{
	private readonly Lazy<PulsantClient> _client;

	public PulsantFixture()
	{
		Configuration = new ConfigurationBuilder()
			.AddUserSecrets<PulsantFixture>()
			.AddEnvironmentVariables()
			.Build();
		_client = new Lazy<PulsantClient>(() => new PulsantClient(CreateOptions()));
	}

	public IConfiguration Configuration { get; }

	/// <summary>A client authenticated as configured, with <see cref="PulsantClientOptions.IsReadOnly"/> on.</summary>
	public PulsantClient Client => _client.Value;

	/// <summary>Builds read-only options from configuration, failing loudly when the key is missing.</summary>
	public PulsantClientOptions CreateOptions() => CreateOptions(static _ => { });

	/// <summary>
	/// Builds read-only options from configuration, then lets <paramref name="tweak"/> change them. Turning
	/// <see cref="PulsantClientOptions.IsReadOnly"/> off is reserved for the service description round trip, which restores
	/// what it changed. Tickets are never written live: they reach Pulsant's support staff.
	/// </summary>
	public PulsantClientOptions CreateOptions(Action<PulsantClientOptions> tweak)
	{
		var options = new PulsantClientOptions
		{
			ApiKey = Required("Pulsant:ApiKey"),
			IsReadOnly = true,
			MaxRetries = 2
		};
		if (Configuration["Pulsant:BaseUrl"] is { Length: > 0 } baseUrl)
		{
			options.BaseUrl = baseUrl;
		}

		tweak(options);
		return options;
	}

	private string Required(string key)
		=> Configuration[key] is { Length: > 0 } value
			? value
			: throw new InvalidOperationException(
				$"Integration tests need '{key}'. Set it with 'dotnet user-secrets set {key} <value> --project Pulsant.Api.IntegrationTest', "
				+ $"or as the environment variable {key.Replace(":", "__", StringComparison.Ordinal)}. See docs/TESTING.md.");

	public void Dispose()
	{
		if (_client.IsValueCreated)
		{
			_client.Value.Dispose();
		}
	}
}
