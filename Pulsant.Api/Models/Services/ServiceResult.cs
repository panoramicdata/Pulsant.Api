using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Services;

/// <summary>A service with a message from Pulsant, as an edit to its description returns it.</summary>
public class ServiceResult : PulsantObject
{
	/// <summary>The service as it now is (<c>service</c>).</summary>
	[JsonPropertyName("service")]
	public Service? Service { get; init; }

	/// <summary>Pulsant's message, such as <c>Service description has been edited</c> (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }
}
