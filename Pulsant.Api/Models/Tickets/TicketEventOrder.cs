using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>The order of a ticket's events in <c>GET tickets/{id}</c> (<c>order</c>).</summary>
public enum TicketEventOrder
{
	/// <summary>An order this library does not recognise; do not send it.</summary>
	Unknown = 0,

	/// <summary>Oldest first, Pulsant's default (<c>oldest</c>).</summary>
	[JsonStringEnumMemberName("oldest")]
	Oldest,

	/// <summary>Newest first (<c>newest</c>).</summary>
	[JsonStringEnumMemberName("newest")]
	Newest
}
