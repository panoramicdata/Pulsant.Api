using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Services;

/// <summary>
/// A service and its type-specific details (<c>GET services/{id}</c>). <see cref="ServiceResult.Message"/> is a note about
/// the details, such as <c>This service type has no extra details to display</c>.
/// </summary>
public sealed class ServiceDetails : ServiceResult
{
	/// <summary>The service type's extra details, as Pulsant sends them (<c>details</c>).</summary>
	/// <remarks>
	/// Unmodelled: every service type seen so far returned an empty list, so their shape is not known.
	/// </remarks>
	[JsonPropertyName("details")]
	public IReadOnlyList<JsonElement> Details { get; init; } = [];
}
