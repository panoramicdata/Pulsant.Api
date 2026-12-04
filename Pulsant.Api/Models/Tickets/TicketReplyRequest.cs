using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>The body of a reply to a ticket (<c>POST tickets/{id}</c>).</summary>
public sealed class TicketReplyRequest
{
	/// <summary>The reply, in plain text (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public required string Message { get; init; }
}
