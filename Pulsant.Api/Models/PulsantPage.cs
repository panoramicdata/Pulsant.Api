using System.Text.Json.Serialization;

namespace Pulsant.Api.Models;

/// <summary>
/// The paging fields a paginated Pulsant response carries alongside its list: <c>results</c>, <c>previousoffset</c> and
/// <c>nextoffset</c>.
/// </summary>
public abstract class PulsantPage : PulsantObject
{
	/// <summary>
	/// The number of entities in this response (<c>results</c>), or <see langword="null"/> when Pulsant did not page it
	/// (as for the events of some tickets).
	/// </summary>
	[JsonPropertyName("results")]
	public int? Results { get; init; }

	/// <summary>The offset of the previous page, or <see langword="null"/> on the first page (<c>previousoffset</c>).</summary>
	[JsonPropertyName("previousoffset")]
	public int? PreviousOffset { get; init; }

	/// <summary>The offset of the next page, or <see langword="null"/> on the last page (<c>nextoffset</c>).</summary>
	[JsonPropertyName("nextoffset")]
	public int? NextOffset { get; init; }
}
