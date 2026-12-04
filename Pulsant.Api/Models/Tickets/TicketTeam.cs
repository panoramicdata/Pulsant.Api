using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>The Pulsant team a new ticket goes to (<c>team</c>).</summary>
public enum TicketTeam
{
	/// <summary>A team this library does not recognise; do not send it.</summary>
	Unknown = 0,

	/// <summary>Technical support, Pulsant's default (<c>support</c>).</summary>
	[JsonStringEnumMemberName("support")]
	Support,

	/// <summary>Finance, for billing questions (<c>finance</c>).</summary>
	[JsonStringEnumMemberName("finance")]
	Finance
}
