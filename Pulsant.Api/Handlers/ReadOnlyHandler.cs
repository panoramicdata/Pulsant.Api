namespace Pulsant.Api.Handlers;

/// <summary>
/// Refuses, before anything is sent, every request other than GET or HEAD. The Pulsant API has no read-only POSTs: every
/// POST, PUT and DELETE adds to or changes a ticket or a service. See <see cref="PulsantClientOptions.IsReadOnly"/>.
/// </summary>
internal sealed class ReadOnlyHandler : DelegatingHandler
{
	/// <inheritdoc />
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request.Method != HttpMethod.Get && request.Method != HttpMethod.Head)
		{
			throw new PulsantReadOnlyException(request.Method.Method, request.RequestUri!.GetLeftPart(UriPartial.Path));
		}

		return base.SendAsync(request, cancellationToken);
	}
}
