using Refit;

namespace Pulsant.Api.Models.Tickets;

/// <summary>Filters, order and paging for <c>GET tickets</c>. The default limit is 50.</summary>
public sealed class TicketListOptions : PageOptions
{
	/// <summary>
	/// The statuses to include, sent comma-separated (<c>status</c>); <see langword="null"/> for Pulsant's default of
	/// open and resolved tickets.
	/// </summary>
	/// <remarks>
	/// Pulsant applies it to tickets with numeric IDs only: tickets with IDs such as <c>CS1234567</c> are listed whatever
	/// their status, so check <see cref="Ticket.Status"/> when that matters.
	/// </remarks>
	[AliasAs("status")]
	public IReadOnlyList<TicketStatus>? Statuses { get; set; }

	/// <summary>Only tickets matching every one of these filters, sent comma-separated (<c>filter</c>).</summary>
	[AliasAs("filter")]
	public IReadOnlyList<TicketFilter>? Filters { get; set; }

	/// <summary>Only tickets whose subject contains this text (<c>search</c>).</summary>
	[AliasAs("search")]
	public string? Search { get; set; }

	/// <summary>The order of the list (<c>order</c>); <see langword="null"/> for Pulsant's default, by creation time.</summary>
	[AliasAs("order")]
	public TicketListOrder? Order { get; set; }
}
