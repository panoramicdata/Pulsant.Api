using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>
/// An event on a ticket, such as a message (<c>events</c> of <c>GET tickets/{id}</c>). Pulsant's offset-less
/// <c>created</c> stays in <see cref="PulsantObject.AdditionalProperties"/>.
/// </summary>
public sealed class TicketEvent : PulsantObject
{
	/// <summary>The event's ID (<c>id</c>): a number or a 32-character hexadecimal string, so always a string.</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>When the event happened (<c>created-iso8601</c>).</summary>
	[JsonPropertyName("created-iso8601")]
	public DateTimeOffset? Created { get; init; }

	/// <summary>The event's kind, such as <c>Message</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The message text, or <see langword="null"/> for an event without one (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }

	/// <summary>The Pulsant staff member who wrote the event, or <see langword="null"/> (<c>staff</c>).</summary>
	[JsonPropertyName("staff")]
	public string? Staff { get; init; }

	/// <summary>The customer who wrote the event, or <see langword="null"/> (<c>customer</c>).</summary>
	[JsonPropertyName("customer")]
	public string? Customer { get; init; }
}
