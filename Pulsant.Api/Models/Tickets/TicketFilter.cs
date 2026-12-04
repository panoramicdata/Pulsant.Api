using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>A filter on the tickets <c>GET tickets</c> lists (<c>filter</c>).</summary>
public enum TicketFilter
{
	/// <summary>A filter this library does not recognise; do not send it.</summary>
	Unknown = 0,

	/// <summary>Only tickets Pulsant counts as yours (<see cref="Ticket.Mine"/>) (<c>mine</c>).</summary>
	[JsonStringEnumMemberName("mine")]
	Mine,

	/// <summary>Only tickets awaiting your response (<see cref="Ticket.Awaiting"/>) (<c>awaiting</c>).</summary>
	[JsonStringEnumMemberName("awaiting")]
	Awaiting
}
