using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>One page of tickets (<c>GET tickets</c>).</summary>
public sealed class TicketList : PulsantPage
{
	/// <summary>The tickets on this page (<c>tickets</c>).</summary>
	[JsonPropertyName("tickets")]
	public IReadOnlyList<Ticket> Tickets { get; init; } = [];
}
