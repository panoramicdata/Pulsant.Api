using Refit;

namespace Pulsant.Api.Models;

/// <summary>
/// The paging parameters every paginated Pulsant command takes. Each command has its own default and maximum
/// <see cref="Limit"/>; <see langword="null"/> leaves a parameter to Pulsant's default.
/// </summary>
public abstract class PageOptions
{
	/// <summary>The maximum number of entities to return (<c>limit</c>).</summary>
	[AliasAs("limit")]
	public int? Limit { get; set; }

	/// <summary>The number of entities to skip before returning (<c>offset</c>).</summary>
	[AliasAs("offset")]
	public int? Offset { get; set; }
}
