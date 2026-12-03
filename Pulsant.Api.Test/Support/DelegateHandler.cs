using System.Collections.Concurrent;

namespace Pulsant.Api.Test.Support;

/// <summary>
/// A thread-safe transport that answers each request with <paramref name="respond"/>, recording the requests and the
/// <c>Auth</c> header each carried when it arrived. For concurrency and timing tests, where <see cref="StubHandler"/>'s
/// queue is not enough.
/// </summary>
internal sealed class DelegateHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
{
	private readonly ConcurrentQueue<(HttpRequestMessage Request, string? Auth)> _requests = new();

	public IReadOnlyList<HttpRequestMessage> Requests => [.. _requests.Select(r => r.Request)];

	public IReadOnlyList<string?> Auths => [.. _requests.Select(r => r.Auth)];

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		_requests.Enqueue((request, StubHandler.HeaderText(request.Headers, "Auth")));
		return respond(request, cancellationToken);
	}
}
