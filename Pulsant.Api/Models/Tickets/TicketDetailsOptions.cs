using Refit;

namespace Pulsant.Api.Models.Tickets;

/// <summary>
/// Order and paging of a ticket's events for <c>GET tickets/{id}</c>. The default limit is 500. Pulsant ignores all three
/// for tickets with IDs such as <c>CS1234567</c>, returning every event in a fixed order.
/// </summary>
public sealed class TicketDetailsOptions : PageOptions
{
	/// <summary>The order of the events (<c>order</c>); <see langword="null"/> for Pulsant's default, oldest first.</summary>
	[AliasAs("order")]
	public TicketEventOrder? Order { get; set; }
}
