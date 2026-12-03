using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Services;

/// <summary>A service on your Pulsant account (<c>services</c>).</summary>
public sealed class Service : PulsantObject
{
	/// <summary>The service's ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public long Id { get; init; }

	/// <summary>The service type, such as <c>crossconnect</c> or <c>cl_colo</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The service's title (<c>title</c>).</summary>
	[JsonPropertyName("title")]
	public string? Title { get; init; }

	/// <summary>Your short description of the service, which may be empty (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The solution the service belongs to (<c>solution</c>).</summary>
	[JsonPropertyName("solution")]
	public string? Solution { get; init; }

	/// <summary>The service's state, such as <c>live</c> (<c>state</c>).</summary>
	[JsonPropertyName("state")]
	public string? State { get; init; }

	/// <summary>Whether your user may view the service's details (<c>canview</c>).</summary>
	[JsonPropertyName("canview")]
	public bool? CanView { get; init; }

	/// <summary>Whether your user may edit the service's description (<c>canedit</c>).</summary>
	[JsonPropertyName("canedit")]
	public bool? CanEdit { get; init; }
}
