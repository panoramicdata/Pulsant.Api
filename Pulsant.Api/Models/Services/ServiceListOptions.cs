using Refit;

namespace Pulsant.Api.Models.Services;

/// <summary>Filters and paging for <c>GET services</c>. The default limit is 50.</summary>
public sealed class ServiceListOptions : PageOptions
{
	/// <summary>The service types to include, such as <c>crossconnect</c>; <see langword="null"/> for all (<c>type</c>).</summary>
	[AliasAs("type")]
	public IReadOnlyList<string>? Types { get; set; }

	/// <summary>Only services whose title or description matches this text (<c>search</c>).</summary>
	[AliasAs("search")]
	public string? Search { get; set; }
}
