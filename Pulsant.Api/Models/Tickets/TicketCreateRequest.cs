using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>The body of a new ticket (<c>POST tickets</c>).</summary>
public sealed class TicketCreateRequest
{
	/// <summary>The ticket's subject (<c>subject</c>).</summary>
	[JsonPropertyName("subject")]
	public required string Subject { get; init; }

	/// <summary>The first message, in plain text (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public required string Message { get; init; }

	/// <summary>The team the ticket goes to (<c>team</c>); <see langword="null"/> for Pulsant's default, support.</summary>
	[JsonPropertyName("team")]
	public TicketTeam? Team { get; init; }

	/// <summary>
	/// The email addresses to notify of the ticket's updates, separated by semicolons (<c>email</c>), such as
	/// <c>ops@example.com;noc@example.com</c>; <see langword="null"/> for your own address.
	/// </summary>
	[JsonPropertyName("email")]
	public string? Email { get; init; }

	/// <summary>The ID of the service the ticket is about (<c>serviceid</c>); <see langword="null"/> for none (0).</summary>
	[JsonPropertyName("serviceid")]
	public long? ServiceId { get; init; }
}
