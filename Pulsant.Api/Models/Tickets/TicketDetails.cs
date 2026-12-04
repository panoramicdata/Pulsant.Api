using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>
/// A ticket and one page of its events (<c>GET tickets/{id}</c>). Tickets with numeric IDs are paged; tickets with IDs
/// such as <c>CS1234567</c> return every event at once, without the paging fields (so <see cref="PulsantPage.Results"/>
/// is <see langword="null"/>).
/// </summary>
public sealed class TicketDetails : PulsantPage
{
	/// <summary>The ticket (<c>ticket</c>).</summary>
	[JsonPropertyName("ticket")]
	public Ticket? Ticket { get; init; }

	/// <summary>The ticket's events on this page, such as messages (<c>events</c>).</summary>
	[JsonPropertyName("events")]
	public IReadOnlyList<TicketEvent> Events { get; init; } = [];
}
