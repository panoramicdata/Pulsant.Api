using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pulsant.Api.Models;

/// <summary>
/// The base of response models: every JSON property the model does not declare is kept in
/// <see cref="AdditionalProperties"/>, so nothing Pulsant sends is lost.
/// </summary>
public abstract class PulsantObject
{
	/// <summary>The properties this model does not declare, by their JSON name.</summary>
	[JsonExtensionData]
	public IDictionary<string, JsonElement> AdditionalProperties { get; init; } = new Dictionary<string, JsonElement>();
}
