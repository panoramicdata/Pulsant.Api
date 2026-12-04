using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>The body of a new subscriber to a ticket (<c>POST tickets/{id}/subscribers</c>).</summary>
public sealed class TicketSubscriberRequest
{
	/// <summary>The email address to notify of the ticket's updates (<c>subscriber</c>).</summary>
	[JsonPropertyName("subscriber")]
	public required string Subscriber { get; init; }
}
