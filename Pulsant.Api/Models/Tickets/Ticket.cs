using System.Text.Json.Serialization;
using Pulsant.Api.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>A support ticket (<c>tickets</c>). Pulsant's offset-less <c>created</c> stays in <see cref="PulsantObject.AdditionalProperties"/>.</summary>
public sealed class Ticket : PulsantObject
{
	/// <summary>
	/// The ticket's ID (<c>id</c>): a number such as <c>12345678</c>, or text such as <c>CS1234567</c>, so always a string.
	/// </summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The ticket's subject (<c>subject</c>).</summary>
	[JsonPropertyName("subject")]
	public string? Subject { get; init; }

	/// <summary>When the ticket was raised (<c>created-iso8601</c>).</summary>
	[JsonPropertyName("created-iso8601")]
	public DateTimeOffset? Created { get; init; }

	/// <summary>When the ticket last changed (<c>updated</c>, UK local time); absent on some tickets.</summary>
	[JsonPropertyName("updated")]
	[JsonConverter(typeof(UkLocalDateTimeOffsetConverter))]
	public DateTimeOffset? Updated { get; init; }

	/// <summary>The ticket's status (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public TicketStatus? Status { get; init; }

	/// <summary>The email addresses notified of the ticket's updates (<c>subscribers</c>).</summary>
	[JsonPropertyName("subscribers")]
	public IReadOnlyList<string> Subscribers { get; init; } = [];

	/// <summary>Whether the ticket is awaiting your response (<c>awaiting</c>).</summary>
	[JsonPropertyName("awaiting")]
	public bool? Awaiting { get; init; }

	/// <summary>Whether Pulsant counts the ticket as yours (<c>mine</c>).</summary>
	[JsonPropertyName("mine")]
	public bool? Mine { get; init; }
}
