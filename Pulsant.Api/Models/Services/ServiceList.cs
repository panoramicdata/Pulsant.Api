using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Services;

/// <summary>One page of services (<c>GET services</c>).</summary>
public sealed class ServiceList : PulsantPage
{
	/// <summary>The services on this page (<c>services</c>).</summary>
	[JsonPropertyName("services")]
	public IReadOnlyList<Service> Services { get; init; } = [];
}
