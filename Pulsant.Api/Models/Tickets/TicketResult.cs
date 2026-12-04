using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>
/// What a change to a ticket returns: the ticket and a message from Pulsant. Anything else Pulsant sends is kept in
/// <see cref="PulsantObject.AdditionalProperties"/>.
/// </summary>
/// <remarks>
/// Only <c>ticket.id</c> of a new ticket is documented (<c>POST tickets</c>); the rest of this shape, and the response to
/// replies and subscriber changes, has not been verified against the live API, since ticket changes reach Pulsant's
/// support staff.
/// </remarks>
public sealed class TicketResult : PulsantObject
{
	/// <summary>The ticket, such as the new ticket with its <see cref="Ticket.Id"/> (<c>ticket</c>).</summary>
	[JsonPropertyName("ticket")]
	public Ticket? Ticket { get; init; }

	/// <summary>Pulsant's message about the change, if any (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }
}
