using Refit;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace Pulsant.Api.Serialization;

/// <summary>
/// Refit content serializer for Pulsant: request bodies are written as JSON with <see cref="PulsantJson.Options"/> and
/// buffered, so a request can be retried; responses are read as JSON with the same options.
/// </summary>
internal sealed class PulsantContentSerializer : IHttpContentSerializer, IReflectionFieldNameProvider
{
	private readonly SystemTextJsonContentSerializer _json = new(PulsantJson.Options);

	/// <inheritdoc />
	public HttpContent ToHttpContent<T>(T item)
	{
		ArgumentNullException.ThrowIfNull(item);

		// StringContent is a ByteArrayContent: buffered, so it can be replayed on retry.
		return new StringContent(
			JsonSerializer.Serialize(item, item.GetType(), PulsantJson.Options),
			Encoding.UTF8,
			new MediaTypeHeaderValue("application/json"));
	}

	/// <inheritdoc />
	public Task<T?> FromHttpContentAsync<T>(HttpContent content, CancellationToken cancellationToken = default)
		=> _json.FromHttpContentAsync<T>(content, cancellationToken);

	/// <inheritdoc />
	public string? GetFieldNameForProperty(PropertyInfo propertyInfo)
		=> propertyInfo.GetCustomAttribute<System.Text.Json.Serialization.JsonPropertyNameAttribute>()?.Name;
}
