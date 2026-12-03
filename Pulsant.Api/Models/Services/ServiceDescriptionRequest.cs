using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Services;

/// <summary>The body of an edit to a service's description (<c>PUT services/{id}</c>).</summary>
public sealed class ServiceDescriptionRequest
{
	/// <summary>The new short description, in plain text (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public required string Description { get; init; }
}
