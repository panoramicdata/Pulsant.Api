using System.Net;

namespace Pulsant.Api.Test.Support;

internal static class TestClient
{
	public const string BaseUrl = "https://pulsant.test/api/";

	/// <summary>The <c>Auth</c> header every request of a <see cref="Create(StubHandler, Action{PulsantClientOptions}?)"/> client carries.</summary>
	public const string ApiKey = "TEST-not-a-real-key";

	/// <summary>A client for <see cref="BaseUrl"/> with a fake API key and no retries.</summary>
	public static PulsantClient Create(StubHandler stub, Action<PulsantClientOptions>? tweak = null)
		=> Create((HttpMessageHandler)stub, tweak);

	/// <summary>As <see cref="Create(StubHandler, Action{PulsantClientOptions}?)"/>, over any transport.</summary>
	public static PulsantClient Create(HttpMessageHandler transport, Action<PulsantClientOptions>? tweak = null)
	{
		var options = new PulsantClientOptions
		{
			BaseUrl = BaseUrl,
			ApiKey = ApiKey,
			MaxRetries = 0
		};
		tweak?.Invoke(options);
		return new PulsantClient(options, transport);
	}

	/// <summary>A stub that answers one request with <paramref name="json"/>.</summary>
	public static StubHandler Stub(string json, HttpStatusCode status = HttpStatusCode.OK)
	{
		var stub = new StubHandler();
		stub.Enqueue(status, json);
		return stub;
	}

	/// <summary>
	/// Sends <paramref name="call"/> through a client whose transport answers <paramref name="response"/>, and returns the
	/// one request it made.
	/// </summary>
	public static async Task<RecordedCall> CaptureAsync(Func<PulsantClient, CancellationToken, Task> call, string response = "{}")
	{
		var stub = Stub(response);
		using var client = Create(stub);
		await call(client, TestContext.Current.CancellationToken);
		return stub.Calls.Should().ContainSingle().Subject;
	}

	/// <summary>Sends <paramref name="call"/> through a client whose transport answers <paramref name="response"/>, and returns what it read.</summary>
	public static async Task<T> ReadAsync<T>(Func<PulsantClient, CancellationToken, Task<T>> call, string response)
	{
		using var client = Create(Stub(response));
		return await call(client, TestContext.Current.CancellationToken);
	}

	/// <summary>Asserts that <paramref name="call"/> raises <see cref="PulsantApiException"/> when Pulsant answers <paramref name="status"/> and <paramref name="response"/>.</summary>
	public static async Task ShouldFailAsync(Func<PulsantClient, CancellationToken, Task> call, HttpStatusCode status, string response, string message)
	{
		using var client = Create(Stub(response, status));
		await ShouldFailWithAsync(() => call(client, TestContext.Current.CancellationToken), status, message);
	}

	/// <summary>Asserts that <paramref name="act"/> raises <see cref="PulsantApiException"/> with the status and message.</summary>
	public static async Task ShouldFailWithAsync(Func<Task> act, HttpStatusCode status, string message)
	{
		var thrown = await act.Should().ThrowAsync<PulsantApiException>();
		thrown.Which.StatusCode.Should().Be(status);
		thrown.Which.Message.Should().Be(message);
	}
}
