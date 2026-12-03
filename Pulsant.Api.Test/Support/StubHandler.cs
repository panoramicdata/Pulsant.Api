using System.Net;
using System.Net.Http.Headers;

namespace Pulsant.Api.Test.Support;

internal sealed record RecordedCall(HttpMethod Method, Uri Uri, string? Body, HttpRequestHeaders Headers)
{
	/// <summary>The request Content-Type media type, or <see langword="null"/> without a body.</summary>
	public string? ContentType { get; init; }

	/// <summary>
	/// The <c>Auth</c> header as it was when the request arrived. <see cref="Headers"/> is the live collection, which a
	/// handler that resends the same request (retry) can change afterwards.
	/// </summary>
	public string? Auth { get; init; }

	/// <summary>The <c>Accept</c> header as it was when the request arrived.</summary>
	public string? Accept { get; init; }

	/// <summary>The <c>User-Agent</c> header as it was when the request arrived.</summary>
	public string? UserAgent { get; init; }
}

internal sealed class StubHandler : HttpMessageHandler
{
	private readonly Queue<Func<HttpResponseMessage>> _responses = new();

	public List<RecordedCall> Calls { get; } = [];

	public void Enqueue(HttpStatusCode status, string json = "{}", Action<HttpResponseMessage>? configure = null)
		=> _responses.Enqueue(() =>
		{
			var response = new HttpResponseMessage(status)
			{
				Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
			};
			configure?.Invoke(response);
			return response;
		});

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		// Each body is read exactly once, as a real transport would, so non-seekable streams work.
		var content = request.Content;
		var body = content is null ? null : await content.ReadAsStringAsync(cancellationToken);
		Calls.Add(new RecordedCall(request.Method, request.RequestUri!, body, request.Headers)
		{
			ContentType = content?.Headers.ContentType?.MediaType,
			Auth = HeaderText(request.Headers, "Auth"),
			Accept = HeaderText(request.Headers, "Accept"),
			UserAgent = request.Headers.UserAgent.Count == 0 ? null : request.Headers.UserAgent.ToString()
		});
		return _responses.Dequeue()();
	}

	internal static string? HeaderText(HttpRequestHeaders headers, string name)
		=> headers.TryGetValues(name, out var values) ? string.Join(", ", values) : null;
}
