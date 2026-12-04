using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>The order of the tickets <c>GET tickets</c> lists (<c>order</c>).</summary>
public enum TicketListOrder
{
	/// <summary>An order this library does not recognise; do not send it.</summary>
	Unknown = 0,

	/// <summary>By creation time, Pulsant's default (<c>created</c>).</summary>
	[JsonStringEnumMemberName("created")]
	Created,

	/// <summary>By last update time (<c>updated</c>).</summary>
	[JsonStringEnumMemberName("updated")]
	Updated
}
